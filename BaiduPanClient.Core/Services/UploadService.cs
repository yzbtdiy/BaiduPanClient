using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using BaiduPanClient.Core.Models;

namespace BaiduPanClient.Core.Services;

public class UploadService(HttpClient httpClient, AppSettings settings) : IUploadService
{
    private const long BlockSize = 4 * 1024 * 1024; // 4MB per block
    private const string PanBaseUrl = "https://pan.baidu.com";
    private string AccessToken => settings.AccessToken;

    public async Task<CreateFileResponse?> UploadFileAsync(
        string localFilePath,
        string remotePath,
        IProgress<(long uploaded, long total)>? progress = null,
        CancellationToken ct = default)
    {
        var fileInfo = new FileInfo(localFilePath);
        if (!fileInfo.Exists)
            throw new FileNotFoundException("本地文件不存在", localFilePath);

        var fileSize = fileInfo.Length;
        var blockMd5List = await ComputeBlockMd5sAsync(localFilePath, ct);

        // Step 1: Precreate
        var precreate = await PrecreateAsync(remotePath, fileSize, blockMd5List, ct);
        if (precreate == null || !precreate.IsSuccess)
            throw new InvalidOperationException($"预上传失败: errno={precreate?.Errno}");

        // Step 2: Get upload domain
        var uploadHost = await GetUploadHostAsync(remotePath, precreate.UploadId, ct);

        // Step 3: Upload blocks
        var uploadedMd5s = new string[blockMd5List.Count];
        var blocksToUpload = precreate.BlockList.Count > 0 ? precreate.BlockList : Enumerable.Range(0, blockMd5List.Count).ToList();
        long totalUploaded = 0;

        await using var fs = File.OpenRead(localFilePath);
        foreach (var blockIndex in blocksToUpload)
        {
            ct.ThrowIfCancellationRequested();
            var offset = (long)blockIndex * BlockSize;
            var length = Math.Min(BlockSize, fileSize - offset);
            fs.Seek(offset, SeekOrigin.Begin);

            var blockData = new byte[length];
            await fs.ReadExactlyAsync(blockData, ct);

            var md5 = await UploadBlockAsync(uploadHost, remotePath, precreate.UploadId, blockIndex, blockData, ct);
            uploadedMd5s[blockIndex] = md5;

            totalUploaded += length;
            progress?.Report((totalUploaded, fileSize));
        }

        // Fill in precomputed md5s for blocks not needed to re-upload
        for (int i = 0; i < blockMd5List.Count; i++)
        {
            if (string.IsNullOrEmpty(uploadedMd5s[i]))
                uploadedMd5s[i] = blockMd5List[i];
        }

        // Step 4: Create file
        return await CreateFileAsync(remotePath, fileSize, precreate.UploadId,
            uploadedMd5s.Where(m => !string.IsNullOrEmpty(m)).ToList(), ct);
    }

    private async Task<List<string>> ComputeBlockMd5sAsync(string filePath, CancellationToken ct)
    {
        var md5s = new List<string>();
        await using var fs = File.OpenRead(filePath);
        var buffer = new byte[BlockSize];
        int read;
        while ((read = await fs.ReadAsync(buffer.AsMemory(0, (int)Math.Min(BlockSize, fs.Length - fs.Position)), ct)) > 0)
        {
            var hash = MD5.HashData(buffer.AsSpan(0, read));
            md5s.Add(Convert.ToHexString(hash).ToLowerInvariant());
        }
        return md5s;
    }

    private async Task<PrecreateResponse?> PrecreateAsync(string path, long size,
        List<string> blockMd5List, CancellationToken ct)
    {
        var url = $"{PanBaseUrl}/rest/2.0/xpan/file?method=precreate&access_token={AccessToken}";
        var blockListJson = JsonSerializer.Serialize(blockMd5List);
        var body = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["path"] = path,
            ["size"] = size.ToString(),
            ["isdir"] = "0",
            ["autoinit"] = "1",
            ["rtype"] = "1",
            ["block_list"] = blockListJson
        });
        using var request = new HttpRequestMessage(HttpMethod.Post, url) { Content = body };
        request.Headers.Add("User-Agent", "pan.baidu.com");
        using var response = await httpClient.SendAsync(request, ct);
        response.EnsureSuccessStatusCode();
        var bytes = await response.Content.ReadAsByteArrayAsync(ct);
        var json = System.Text.Encoding.UTF8.GetString(bytes);
        return JsonSerializer.Deserialize<PrecreateResponse>(json);
    }

    private async Task<string> GetUploadHostAsync(string path, string uploadId, CancellationToken ct)
    {
        // 直接返回备用上传服务器，跳过定位 API（避免域名解析问题）
        // 备用服务器列表：c3, c4, d4, e4, g3 等
        return await Task.FromResult("c3.pcs.baidu.com");
    }

    private async Task<string> UploadBlockAsync(string uploadHost, string path, string uploadId,
        int partSeq, byte[] data, CancellationToken ct)
    {
        var encodedPath = Uri.EscapeDataString(path);
        var url = $"https://{uploadHost}/rest/2.0/pcs/superfile2?method=upload&access_token={AccessToken}" +
                  $"&type=tmpfile&path={encodedPath}&uploadid={uploadId}&partseq={partSeq}";

        using var content = new MultipartFormDataContent();
        using var byteContent = new ByteArrayContent(data);
        byteContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");
        content.Add(byteContent, "file", "blob");

        using var request = new HttpRequestMessage(HttpMethod.Post, url) { Content = content };
        request.Headers.Add("User-Agent", "pan.baidu.com");
        using var response = await httpClient.SendAsync(request, ct);
        response.EnsureSuccessStatusCode();

        var bytes = await response.Content.ReadAsByteArrayAsync(ct);
        var json = System.Text.Encoding.UTF8.GetString(bytes);
        var result = JsonSerializer.Deserialize<UploadBlockResponse>(json);
        return result?.Md5 ?? string.Empty;
    }

    private async Task<CreateFileResponse?> CreateFileAsync(string path, long size,
        string uploadId, List<string> blockMd5s, CancellationToken ct)
    {
        var url = $"{PanBaseUrl}/rest/2.0/xpan/file?method=create&access_token={AccessToken}";
        var blockListJson = JsonSerializer.Serialize(blockMd5s);
        var body = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["path"] = path,
            ["size"] = size.ToString(),
            ["isdir"] = "0",
            ["rtype"] = "3",
            ["uploadid"] = uploadId,
            ["block_list"] = blockListJson
        });
        using var request = new HttpRequestMessage(HttpMethod.Post, url) { Content = body };
        request.Headers.Add("User-Agent", "pan.baidu.com");
        using var response = await httpClient.SendAsync(request, ct);
        response.EnsureSuccessStatusCode();
        var bytes = await response.Content.ReadAsByteArrayAsync(ct);
        var json = System.Text.Encoding.UTF8.GetString(bytes);
        return JsonSerializer.Deserialize<CreateFileResponse>(json);
    }

    private sealed class UploadBlockResponse
    {
        [JsonPropertyName("md5")]
        public string Md5 { get; set; } = string.Empty;

        [JsonPropertyName("request_id")]
        public long RequestId { get; set; }
    }
}

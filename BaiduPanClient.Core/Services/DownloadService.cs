using BaiduPanClient.Core.Models;

namespace BaiduPanClient.Core.Services;

public class DownloadService(HttpClient httpClient, AppSettings settings, IBaiduPanService panService) : IDownloadService
{
    private string AccessToken => settings.AccessToken;

    public async Task<string?> GetDownloadLinkAsync(ulong fsId, CancellationToken ct = default)
    {
        var metas = await panService.GetFileMetasAsync([fsId], dlink: true, thumb: false, ct);
        return metas?.List.FirstOrDefault()?.Dlink;
    }

    public async Task DownloadFileAsync(
        string dlink,
        string localFilePath,
        long fileSize = 0,
        IProgress<(long downloaded, long total)>? progress = null,
        CancellationToken ct = default)
    {
        var downloadUrl = dlink.Contains('?')
            ? $"{dlink}&access_token={AccessToken}"
            : $"{dlink}?access_token={AccessToken}";

        using var request = new HttpRequestMessage(HttpMethod.Get, downloadUrl);

        var directory = Path.GetDirectoryName(localFilePath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        using var response = await httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct);
        response.EnsureSuccessStatusCode();

        var totalBytes = response.Content.Headers.ContentLength ?? fileSize;

        await using var contentStream = await response.Content.ReadAsStreamAsync(ct);
        await using var fileStream = new FileStream(localFilePath, FileMode.Create, FileAccess.Write, FileShare.None, 8192, true);

        var buffer = new byte[81920]; // 80KB buffer
        long downloaded = 0;
        int read;

        while ((read = await contentStream.ReadAsync(buffer, ct)) > 0)
        {
            await fileStream.WriteAsync(buffer.AsMemory(0, read), ct);
            downloaded += read;
            progress?.Report((downloaded, totalBytes));
        }
    }
}

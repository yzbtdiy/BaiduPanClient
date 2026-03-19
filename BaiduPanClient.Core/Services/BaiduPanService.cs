using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using BaiduPanClient.Core.Models;

namespace BaiduPanClient.Core.Services;

public class BaiduPanService(HttpClient httpClient, AppSettings settings) : IBaiduPanService
{
    private const string PanBaseUrl = "https://pan.baidu.com";
    private string AccessToken => settings.AccessToken;

    #region 用户信息

    public async Task<UserInfo?> GetUserInfoAsync(CancellationToken ct = default)
    {
        var url = $"{PanBaseUrl}/rest/2.0/xpan/nas?method=uinfo&access_token={AccessToken}&vip_version=v2";
        return await GetAsync<UserInfo>(url, ct);
    }

    public async Task<QuotaInfo?> GetQuotaAsync(CancellationToken ct = default)
    {
        var url = $"{PanBaseUrl}/api/quota?access_token={AccessToken}&checkfree=1&checkexpire=1";
        return await GetAsync<QuotaInfo>(url, ct);
    }

    #endregion

    #region 文件列表

    public async Task<FileListResponse?> GetFileListAsync(string dir = "/", string order = "name",
        bool desc = false, int start = 0, int limit = 1000, CancellationToken ct = default)
    {
        var encodedDir = Uri.EscapeDataString(dir);
        var url = $"{PanBaseUrl}/rest/2.0/xpan/file?method=list&dir={encodedDir}&order={order}" +
                  $"&desc={(desc ? 1 : 0)}&start={start}&limit={limit}&web=1&access_token={AccessToken}";
        return await GetAsync<FileListResponse>(url, ct);
    }

    public async Task<FileListResponse?> GetFileListRecursiveAsync(string path = "/", bool recursion = true,
        int start = 0, int limit = 1000, CancellationToken ct = default)
    {
        var encodedPath = Uri.EscapeDataString(path);
        var url = $"{PanBaseUrl}/rest/2.0/xpan/multimedia?method=listall&path={encodedPath}" +
                  $"&recursion={(recursion ? 1 : 0)}&start={start}&limit={limit}&access_token={AccessToken}";
        return await GetAsync<FileListResponse>(url, ct);
    }

    public async Task<List<FileItem>> SearchFilesAsync(string keyword, string dir = "/",
        bool recursion = true, CancellationToken ct = default)
    {
        var encodedKey = Uri.EscapeDataString(keyword);
        var encodedDir = Uri.EscapeDataString(dir);
        var url = $"{PanBaseUrl}/rest/2.0/xpan/file?method=search&key={encodedKey}&dir={encodedDir}" +
                  $"&recursion={(recursion ? 1 : 0)}&web=1&access_token={AccessToken}";
        var result = await GetAsync<FileListResponse>(url, ct);
        return result?.List ?? [];
    }

    public async Task<FileMetasResponse?> GetFileMetasAsync(IEnumerable<ulong> fsIds, bool dlink = false,
        bool thumb = true, CancellationToken ct = default)
    {
        var fsidsJson = "[" + string.Join(",", fsIds) + "]";
        var url = $"{PanBaseUrl}/rest/2.0/xpan/multimedia?method=filemetas&fsids={fsidsJson}" +
                  $"&dlink={(dlink ? 1 : 0)}&thumb={(thumb ? 1 : 0)}&access_token={AccessToken}";
        return await GetAsync<FileMetasResponse>(url, ct);
    }

    #endregion

    #region 文件管理

    public async Task<FileManagerResponse?> RenameAsync(string path, string newName,
        CancellationToken ct = default)
    {
        var fileList = JsonSerializer.Serialize(new[]
        {
            new { path, newname = newName }
        });
        return await FileManagerAsync("rename", fileList, ct);
    }

    public async Task<FileManagerResponse?> MoveAsync(string sourcePath, string destDir, string newName,
        string ondup = "fail", CancellationToken ct = default)
    {
        var dir = destDir.TrimEnd('/');
        var fileList = JsonSerializer.Serialize(new[]
        {
            new { path = sourcePath, dest = dir, newname = newName }
        });
        return await FileManagerAsync("move", fileList, ct, ondup);
    }

    public async Task<FileManagerResponse?> CopyAsync(string sourcePath, string destDir, string newName,
        string ondup = "fail", CancellationToken ct = default)
    {
        var dir = destDir.TrimEnd('/');
        var fileList = JsonSerializer.Serialize(new[]
        {
            new { path = sourcePath, dest = dir, newname = newName }
        });
        return await FileManagerAsync("copy", fileList, ct, ondup);
    }

    public async Task<FileManagerResponse?> DeleteAsync(IEnumerable<string> paths,
        CancellationToken ct = default)
    {
        var fileList = JsonSerializer.Serialize(paths.ToArray());
        return await FileManagerAsync("delete", fileList, ct);
    }

    private async Task<FileManagerResponse?> FileManagerAsync(string opera, string fileList,
        CancellationToken ct, string ondup = "fail")
    {
        var url = $"{PanBaseUrl}/rest/2.0/xpan/file?method=filemanager&opera={opera}&access_token={AccessToken}";
        var body = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["async"] = "1",
            ["filelist"] = fileList,
            ["ondup"] = ondup
        });
        return await PostAsync<FileManagerResponse>(url, body, ct);
    }

    #endregion

    #region 创建文件夹

    public async Task<CreateFileResponse?> CreateDirectoryAsync(string path, CancellationToken ct = default)
    {
        var url = $"{PanBaseUrl}/rest/2.0/xpan/file?method=create&access_token={AccessToken}";
        var body = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["path"] = path,
            ["isdir"] = "1",
            ["rtype"] = "0"
        });
        return await PostAsync<CreateFileResponse>(url, body, ct);
    }

    #endregion

    #region HTTP

    private async Task<T?> GetAsync<T>(string url, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Add("User-Agent", "pan.baidu.com");
        using var response = await httpClient.SendAsync(request, ct);
        response.EnsureSuccessStatusCode();
        var bytes = await response.Content.ReadAsByteArrayAsync(ct);
        var json = System.Text.Encoding.UTF8.GetString(bytes);
        return JsonSerializer.Deserialize<T>(json);
    }

    private async Task<T?> PostAsync<T>(string url, HttpContent content, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, url) { Content = content };
        request.Headers.Add("User-Agent", "pan.baidu.com");
        using var response = await httpClient.SendAsync(request, ct);
        response.EnsureSuccessStatusCode();
        var bytes = await response.Content.ReadAsByteArrayAsync(ct);
        var json = System.Text.Encoding.UTF8.GetString(bytes);
        return JsonSerializer.Deserialize<T>(json);
    }

    #endregion
}

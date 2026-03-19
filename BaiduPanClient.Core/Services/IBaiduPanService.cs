using BaiduPanClient.Core.Models;

namespace BaiduPanClient.Core.Services;

public interface IBaiduPanService
{
    // 用户
    Task<UserInfo?> GetUserInfoAsync(CancellationToken ct = default);
    Task<QuotaInfo?> GetQuotaAsync(CancellationToken ct = default);

    // 文件列表
    Task<FileListResponse?> GetFileListAsync(string dir = "/", string order = "name",
        bool desc = false, int start = 0, int limit = 1000, CancellationToken ct = default);
    Task<FileListResponse?> GetFileListRecursiveAsync(string path = "/", bool recursion = true,
        int start = 0, int limit = 1000, CancellationToken ct = default);
    Task<List<FileItem>> SearchFilesAsync(string keyword, string dir = "/", bool recursion = true,
        CancellationToken ct = default);
    Task<FileMetasResponse?> GetFileMetasAsync(IEnumerable<ulong> fsIds, bool dlink = false,
        bool thumb = true, CancellationToken ct = default);

    // 文件管理
    Task<FileManagerResponse?> RenameAsync(string path, string newName, CancellationToken ct = default);
    Task<FileManagerResponse?> MoveAsync(string sourcePath, string destDir, string newName,
        string ondup = "fail", CancellationToken ct = default);
    Task<FileManagerResponse?> CopyAsync(string sourcePath, string destDir, string newName,
        string ondup = "fail", CancellationToken ct = default);
    Task<FileManagerResponse?> DeleteAsync(IEnumerable<string> paths, CancellationToken ct = default);

    // 创建文件夹
    Task<CreateFileResponse?> CreateDirectoryAsync(string path, CancellationToken ct = default);
}

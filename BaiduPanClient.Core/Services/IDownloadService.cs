using BaiduPanClient.Core.Models;

namespace BaiduPanClient.Core.Services;

public interface IDownloadService
{
    Task DownloadFileAsync(
        string dlink,
        string localFilePath,
        long fileSize = 0,
        IProgress<(long downloaded, long total)>? progress = null,
        CancellationToken ct = default);

    Task<string?> GetDownloadLinkAsync(ulong fsId, CancellationToken ct = default);
}

using BaiduPanClient.Core.Models;

namespace BaiduPanClient.Core.Services;

public interface IUploadService
{
    Task<CreateFileResponse?> UploadFileAsync(
        string localFilePath,
        string remotePath,
        IProgress<(long uploaded, long total)>? progress = null,
        CancellationToken ct = default);
}

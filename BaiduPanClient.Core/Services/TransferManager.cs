using System.Collections.Concurrent;
using System.Collections.ObjectModel;
using BaiduPanClient.Core.Models;

namespace BaiduPanClient.Core.Services;

public interface ITransferManager
{
    ObservableCollection<UploadTask> UploadTasks { get; }
    ObservableCollection<DownloadTask> DownloadTasks { get; }

    void EnqueueUpload(string localFilePath, string remotePath);
    void EnqueueDownload(ulong fsId, string fileName, long fileSize, string localDirectory);
    void CancelTask(Guid taskId);
    void ClearCompleted();
}

public class TransferManager(IUploadService uploadService, IDownloadService downloadService) : ITransferManager
{
    public ObservableCollection<UploadTask> UploadTasks { get; } = [];
    public ObservableCollection<DownloadTask> DownloadTasks { get; } = [];

    private readonly SemaphoreSlim _uploadSemaphore = new(2, 2);
    private readonly SemaphoreSlim _downloadSemaphore = new(3, 3);
    private readonly ConcurrentDictionary<Guid, CancellationTokenSource> _cancellationTokens = new();

    public void EnqueueUpload(string localFilePath, string remotePath)
    {
        var task = new UploadTask
        {
            LocalFilePath = localFilePath,
            RemotePath = remotePath,
            FileName = Path.GetFileName(localFilePath),
            FileSize = new FileInfo(localFilePath).Length
        };
        UploadTasks.Add(task);
        _ = ExecuteUploadAsync(task);
    }

    public void EnqueueDownload(ulong fsId, string fileName, long fileSize, string localDirectory)
    {
        var localPath = Path.Combine(localDirectory, fileName);
        var task = new DownloadTask
        {
            FsId = fsId,
            RemotePath = string.Empty,
            LocalFilePath = localPath,
            FileName = fileName,
            FileSize = fileSize
        };
        DownloadTasks.Add(task);
        _ = ExecuteDownloadAsync(task);
    }

    public void CancelTask(Guid taskId)
    {
        if (_cancellationTokens.TryRemove(taskId, out var cts))
        {
            cts.Cancel();
            cts.Dispose();
        }
    }

    public void ClearCompleted()
    {
        var completedUploads = UploadTasks.Where(t =>
            t.Status is UploadStatus.Completed or UploadStatus.Failed or UploadStatus.Cancelled).ToList();
        foreach (var t in completedUploads) UploadTasks.Remove(t);

        var completedDownloads = DownloadTasks.Where(t =>
            t.Status is DownloadStatus.Completed or DownloadStatus.Failed or DownloadStatus.Cancelled).ToList();
        foreach (var t in completedDownloads) DownloadTasks.Remove(t);
    }

    private async Task ExecuteUploadAsync(UploadTask task)
    {
        var cts = new CancellationTokenSource();
        _cancellationTokens[task.Id] = cts;

        // Capture UI sync context before ConfigureAwait(false) so Progress<T> and PostUI
        // marshal property changes back to the UI thread (required for Avalonia INPC bindings).
        var syncContext = SynchronizationContext.Current;
        void PostUI(Action action)
        {
            if (syncContext != null) syncContext.Post(_ => action(), null);
            else action();
        }

        var progress = new Progress<(long uploaded, long total)>(p => task.UploadedBytes = p.uploaded);

        bool acquired = false;
        try
        {
            await _uploadSemaphore.WaitAsync(cts.Token).ConfigureAwait(false);
            acquired = true;
            PostUI(() => task.Status = UploadStatus.Uploading);
            await uploadService.UploadFileAsync(task.LocalFilePath, task.RemotePath, progress, cts.Token);
            PostUI(() =>
            {
                task.Status = UploadStatus.Completed;
                task.UploadedBytes = task.FileSize;
            });
        }
        catch (OperationCanceledException)
        {
            PostUI(() => task.Status = UploadStatus.Cancelled);
        }
        catch (Exception ex)
        {
            PostUI(() =>
            {
                task.Status = UploadStatus.Failed;
                task.ErrorMessage = ex.Message;
            });
        }
        finally
        {
            if (acquired) _uploadSemaphore.Release();
            _cancellationTokens.TryRemove(task.Id, out _);
        }
    }

    private async Task ExecuteDownloadAsync(DownloadTask task)
    {
        var cts = new CancellationTokenSource();
        _cancellationTokens[task.Id] = cts;

        var syncContext = SynchronizationContext.Current;
        void PostUI(Action action)
        {
            if (syncContext != null) syncContext.Post(_ => action(), null);
            else action();
        }

        var progress = new Progress<(long downloaded, long total)>(p =>
        {
            task.DownloadedBytes = p.downloaded;
            if (p.total > 0) task.FileSize = p.total;
        });

        bool acquired = false;
        try
        {
            await _downloadSemaphore.WaitAsync(cts.Token).ConfigureAwait(false);
            acquired = true;
            PostUI(() => task.Status = DownloadStatus.Downloading);

            var dlink = await downloadService.GetDownloadLinkAsync(task.FsId, cts.Token);
            if (string.IsNullOrEmpty(dlink))
                throw new InvalidOperationException("无法获取下载地址");

            await downloadService.DownloadFileAsync(dlink, task.LocalFilePath, task.FileSize, progress, cts.Token);
            PostUI(() =>
            {
                task.Status = DownloadStatus.Completed;
                task.DownloadedBytes = task.FileSize;
            });
        }
        catch (OperationCanceledException)
        {
            PostUI(() => task.Status = DownloadStatus.Cancelled);
        }
        catch (Exception ex)
        {
            PostUI(() =>
            {
                task.Status = DownloadStatus.Failed;
                task.ErrorMessage = ex.Message;
            });
        }
        finally
        {
            if (acquired) _downloadSemaphore.Release();
            _cancellationTokens.TryRemove(task.Id, out _);
        }
    }
}

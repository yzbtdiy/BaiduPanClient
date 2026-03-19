using CommunityToolkit.Mvvm.ComponentModel;

namespace BaiduPanClient.Core.Models;

public partial class UploadTask : ObservableObject
{
    public Guid Id { get; } = Guid.NewGuid();
    public string LocalFilePath { get; set; } = string.Empty;
    public string RemotePath { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Progress))]
    [NotifyPropertyChangedFor(nameof(FileSizeDisplay))]
    private long _fileSize;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Progress))]
    [NotifyPropertyChangedFor(nameof(UploadedDisplay))]
    private long _uploadedBytes;

    [ObservableProperty]
    private UploadStatus _status = UploadStatus.Pending;

    [ObservableProperty]
    private string? _errorMessage;

    public double Progress => FileSize > 0 ? (double)UploadedBytes / FileSize * 100 : 0;
    public string FileSizeDisplay => FormatBytes(FileSize);
    public string UploadedDisplay => FormatBytes(UploadedBytes);

    private static string FormatBytes(long bytes)
    {
        string[] units = ["B", "KB", "MB", "GB"];
        double value = bytes;
        int unit = 0;
        while (value >= 1024 && unit < units.Length - 1) { value /= 1024; unit++; }
        return $"{value:F1} {units[unit]}";
    }
}

public enum UploadStatus
{
    Pending,
    Uploading,
    Completed,
    Failed,
    Cancelled
}

public partial class DownloadTask : ObservableObject
{
    public Guid Id { get; } = Guid.NewGuid();
    public string RemotePath { get; set; } = string.Empty;
    public string LocalFilePath { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public ulong FsId { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Progress))]
    private long _fileSize;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Progress))]
    private long _downloadedBytes;

    [ObservableProperty]
    private DownloadStatus _status = DownloadStatus.Pending;

    [ObservableProperty]
    private string? _errorMessage;

    public double Progress => FileSize > 0 ? (double)DownloadedBytes / FileSize * 100 : 0;
}

public enum DownloadStatus
{
    Pending,
    Downloading,
    Completed,
    Failed,
    Cancelled
}

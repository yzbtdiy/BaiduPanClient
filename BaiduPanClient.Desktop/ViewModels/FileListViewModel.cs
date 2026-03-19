using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BaiduPanClient.Core.Models;
using BaiduPanClient.Core.Services;

namespace BaiduPanClient.Desktop.ViewModels;

public partial class FileListViewModel : ViewModelBase
{
    private readonly IBaiduPanService _panService;
    private readonly ITransferManager _transferManager;
    private readonly AppSettings _settings;

    [ObservableProperty]
    private ObservableCollection<FileItem> _files = [];

    [ObservableProperty]
    private ObservableCollection<BreadcrumbItem> _breadcrumbs = [];

    [ObservableProperty]
    private FileItem? _selectedFile;

    [ObservableProperty]
    private string _currentPath = "/";

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [ObservableProperty]
    private string _searchKeyword = string.Empty;

    [ObservableProperty]
    private bool _isSearchMode;

    [ObservableProperty]
    private bool _showHidden;

    [ObservableProperty]
    private string _sortBy = "name";

    [ObservableProperty]
    private bool _sortDesc;

    [ObservableProperty] 
    private bool _isGridView;

    private CancellationTokenSource? _loadCts;

    public FileListViewModel(IBaiduPanService panService, ITransferManager transferManager, AppSettings settings)
    {
        _panService = panService;
        _transferManager = transferManager;
        _settings = settings;
        Breadcrumbs.Add(new BreadcrumbItem { Name = "全部文件", Path = "/" });
    }

    public async Task InitAsync()
    {
        await LoadFilesAsync("/");
    }

    [RelayCommand]
    public async Task LoadFilesAsync(string? path = null)
    {
        path ??= CurrentPath;
        _loadCts?.Cancel();
        _loadCts = new CancellationTokenSource();
        var ct = _loadCts.Token;

        IsLoading = true;
        StatusMessage = "加载中...";
        IsSearchMode = false;

        try
        {
            var result = await _panService.GetFileListAsync(
                dir: path,
                order: SortBy,
                desc: SortDesc,
                limit: 1000,
                ct: ct);

            if (ct.IsCancellationRequested) return;

            Files.Clear();
            if (result?.List != null)
            {
                foreach (var f in result.List)
                    Files.Add(f);
            }

            CurrentPath = path;
            UpdateBreadcrumbs(path);
            StatusMessage = $"{Files.Count} 个项目";
        }
        catch (OperationCanceledException) { }
        catch (Exception ex)
        {
            StatusMessage = $"加载失败: {ex.Message}";
        }
        finally
        {
            if (!ct.IsCancellationRequested)
                IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task NavigateToAsync(string path)
    {
        await LoadFilesAsync(path);
    }

    [RelayCommand]
    private async Task OpenItemAsync(FileItem? item)
    {
        item ??= SelectedFile;
        if (item == null) return;

        if (item.IsDirectory)
        {
            await LoadFilesAsync(item.Path);
        }
    }

    [RelayCommand]
    private async Task NavigateUpAsync()
    {
        if (CurrentPath == "/") return;
        var parent = Path.GetDirectoryName(CurrentPath.TrimEnd('/'))?.Replace('\\', '/') ?? "/";
        if (string.IsNullOrEmpty(parent)) parent = "/";
        await LoadFilesAsync(parent);
    }

    [RelayCommand]
    private async Task SearchAsync()
    {
        if (string.IsNullOrWhiteSpace(SearchKeyword)) return;

        _loadCts?.Cancel();
        _loadCts = new CancellationTokenSource();
        var ct = _loadCts.Token;

        IsLoading = true;
        IsSearchMode = true;
        StatusMessage = $"搜索 \"{SearchKeyword}\"...";

        try
        {
            var results = await _panService.SearchFilesAsync(SearchKeyword, CurrentPath, true, ct);
            Files.Clear();
            foreach (var f in results) Files.Add(f);
            StatusMessage = $"找到 {Files.Count} 个结果";
        }
        catch (OperationCanceledException) { }
        catch (Exception ex)
        {
            StatusMessage = $"搜索失败: {ex.Message}";
        }
        finally
        {
            if (!ct.IsCancellationRequested)
                IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task ClearSearchAsync()
    {
        SearchKeyword = string.Empty;
        await LoadFilesAsync(CurrentPath);
    }

    [RelayCommand]
    private async Task RenameAsync(FileItem? item)
    {
        item ??= SelectedFile;
        if (item == null) return;

        // Dialog handled in the view, this receives the new name
    }

    public async Task RenameFileAsync(FileItem item, string newName)
    {
        if (string.IsNullOrWhiteSpace(newName) || newName == item.ServerFilename) return;

        try
        {
            IsLoading = true;
            var result = await _panService.RenameAsync(item.Path, newName);
            if (result?.IsSuccess == true)
            {
                await LoadFilesAsync(CurrentPath);
            }
            else
            {
                StatusMessage = $"重命名失败: errno={result?.Errno}";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"重命名失败: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    public async Task DeleteAsync(FileItem? item)
    {
        item ??= SelectedFile;
        if (item == null) return;

        try
        {
            IsLoading = true;
            var result = await _panService.DeleteAsync([item.Path]);
            if (result?.IsSuccess == true)
            {
                Files.Remove(item);
                StatusMessage = "已删除";
            }
            else
            {
                StatusMessage = $"删除失败: errno={result?.Errno}";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"删除失败: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    public async Task CreateDirectoryAsync(string? dirName)
    {
        if (string.IsNullOrWhiteSpace(dirName)) return;
        var newPath = CurrentPath.TrimEnd('/') + "/" + dirName.Trim('/');

        try
        {
            IsLoading = true;
            var result = await _panService.CreateDirectoryAsync(newPath);
            if (result?.IsSuccess == true)
            {
                await LoadFilesAsync(CurrentPath);
            }
            else
            {
                StatusMessage = $"创建文件夹失败: {(result?.Errno == -8 ? "文件夹已存在" : $"errno={result?.Errno}")}";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"创建文件夹失败: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    public void EnqueueUpload(string localFilePath)
    {
        var remotePath = CurrentPath.TrimEnd('/') + "/" + Path.GetFileName(localFilePath);
        // If current path is not under app directory (/apps/{appname}), redirect there
        if (!remotePath.StartsWith(_settings.AppDirectory))
        {
            remotePath = _settings.AppDirectory + "/" + Path.GetFileName(localFilePath);
        }
        _transferManager.EnqueueUpload(localFilePath, remotePath);
    }

    public void EnqueueDownload(FileItem item, string localDirectory)
    {
        _transferManager.EnqueueDownload(item.FsId, item.ServerFilename, item.Size, localDirectory);
    }

    /// <summary>
    /// Upload an entire local directory
    /// </summary>
    public void EnqueueUploadDirectory(string localDirectoryPath)
    {
        if (!Directory.Exists(localDirectoryPath)) return;

        var dirName = Path.GetFileName(localDirectoryPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
        var remoteBasePath = CurrentPath.TrimEnd('/') + "/" + dirName;
        
        // If current path is not under app directory, redirect to app directory
        if (!remoteBasePath.StartsWith(_settings.AppDirectory))
        {
            remoteBasePath = _settings.AppDirectory + "/" + dirName;
        }

        // Recursively upload all files
        UploadDirectoryRecursive(localDirectoryPath, remoteBasePath);
    }

    private void UploadDirectoryRecursive(string localDir, string remoteDir)
    {
        try
        {
            // Upload all files in current directory
            foreach (var file in Directory.GetFiles(localDir))
            {
                var fileName = Path.GetFileName(file);
                var remotePath = remoteDir + "/" + fileName;
                _transferManager.EnqueueUpload(file, remotePath);
            }

            // Recursively process subdirectories
            foreach (var subDir in Directory.GetDirectories(localDir))
            {
                var subDirName = Path.GetFileName(subDir);
                var remoteSubDir = remoteDir + "/" + subDirName;
                UploadDirectoryRecursive(subDir, remoteSubDir);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[UploadDirectoryRecursive] Error: {ex}");
        }
    }

    /// <summary>
    /// Download all files from a remote directory
    /// </summary>
    public async Task EnqueueDownloadDirectoryAsync(string remotePath, string localDirectory)
    {
        try
        {
            await DownloadDirectoryRecursiveAsync(remotePath, localDirectory);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[EnqueueDownloadDirectoryAsync] Error: {ex}");
        }
    }

    private async Task DownloadDirectoryRecursiveAsync(string remotePath, string localDirectory)
    {
        try
        {
            // Get all files and folders in the remote directory
            var result = await _panService.GetFileListAsync(dir: remotePath, limit: 1000);
            
            if (result?.List == null) return;

            foreach (var item in result.List)
            {
                if (item.IsDirectory)
                {
                    // Create local subdirectory and download recursively
                    var subDirName = item.ServerFilename;
                    var localSubDir = Path.Combine(localDirectory, subDirName);
                    Directory.CreateDirectory(localSubDir);
                    await DownloadDirectoryRecursiveAsync(item.Path, localSubDir);
                }
                else
                {
                    // Enqueue file download
                    _transferManager.EnqueueDownload(item.FsId, item.ServerFilename, item.Size, localDirectory);
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[DownloadDirectoryRecursiveAsync] Error: {ex}");
        }
    }

    public void ToggleSortDesc()
    {
        SortDesc = !SortDesc;
        _ = LoadFilesAsync(CurrentPath);
    }

    public async Task SetSortByAsync(string sortBy)
    {
        SortBy = sortBy;
        await LoadFilesAsync(CurrentPath);
    }

    private void UpdateBreadcrumbs(string path)
    {
        Breadcrumbs.Clear();
        Breadcrumbs.Add(new BreadcrumbItem { Name = "全部文件", Path = "/" });

        if (path == "/") return;

        var parts = path.Trim('/').Split('/');
        var accumulated = "";
        foreach (var part in parts)
        {
            accumulated += "/" + part;
            Breadcrumbs.Add(new BreadcrumbItem { Name = part, Path = accumulated });
        }
    }
}

public class BreadcrumbItem
{
    public string Name { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
}

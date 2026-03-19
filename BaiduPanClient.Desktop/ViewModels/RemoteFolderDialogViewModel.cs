using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BaiduPanClient.Core.Models;
using BaiduPanClient.Core.Services;

namespace BaiduPanClient.Desktop.ViewModels;

public partial class RemoteFolderDialogViewModel : ViewModelBase
{
    private readonly IBaiduPanService _panService;

    [ObservableProperty]
    private ObservableCollection<RemoteFolderItem> _folders = [];

    [ObservableProperty]
    private ObservableCollection<BreadcrumbItem> _breadcrumbs = [];

    [ObservableProperty]
    private RemoteFolderItem? _selectedFolder;

    [ObservableProperty]
    private string _currentPath = "/";

    [ObservableProperty]
    private bool _isLoading;

    public bool CanConfirm => !string.IsNullOrEmpty(CurrentPath) && CurrentPath != "/";

    public event EventHandler<string>? OnConfirm;

    public RemoteFolderDialogViewModel(IBaiduPanService panService)
    {
        _panService = panService;
        Breadcrumbs.Add(new BreadcrumbItem { Name = "全部文件", Path = "/" });
        _ = LoadFoldersAsync("/");
    }

    public async Task LoadFoldersAsync(string? path = null)
    {
        path ??= CurrentPath;
        IsLoading = true;
        Folders.Clear();

        try
        {
            var result = await _panService.GetFileListAsync(
                dir: path,
                limit: 1000);

            if (result?.List != null)
            {
                foreach (var f in result.List.Where(f => f.IsDirectory))
                {
                    Folders.Add(new RemoteFolderItem
                    {
                        Name = f.ServerFilename,
                        Path = f.Path,
                        FsId = f.FsId
                    });
                }
            }

            CurrentPath = path;
            UpdateBreadcrumbs(path);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LoadFoldersAsync] {ex}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task NavigateUpAsync()
    {
        if (CurrentPath == "/") return;
        
        var parent = System.IO.Path.GetDirectoryName(CurrentPath.TrimEnd('/'))?.Replace('\\', '/') ?? "/";
        if (string.IsNullOrEmpty(parent)) parent = "/";
        
        await LoadFoldersAsync(parent);
    }

    [RelayCommand]
    private async Task OpenSelectedFolderAsync()
    {
        if (SelectedFolder == null) return;
        await LoadFoldersAsync(SelectedFolder.Path);
    }

    [RelayCommand]
    private void Confirm()
    {
        if (CanConfirm)
        {
            OnConfirm?.Invoke(this, CurrentPath);
        }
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

public class RemoteFolderItem
{
    public string Name { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public ulong FsId { get; set; }
}

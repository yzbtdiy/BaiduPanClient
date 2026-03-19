using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using BaiduPanClient.Core.Models;
using BaiduPanClient.Desktop.ViewModels;

namespace BaiduPanClient.Desktop.Views;

public partial class FileListView : UserControl
{
    public FileListView()
    {
        InitializeComponent();
        AttachEventHandlers();
    }

    private FileListViewModel? ViewModel => DataContext as FileListViewModel;

    private void AttachEventHandlers()
    {
        // Double click to navigate
        var listBox = this.FindControl<ListBox>("FileListBox");
        if (listBox != null)
        {
            listBox.DoubleTapped += OnFileListDoubleTapped;
            listBox.AddHandler(Button.ClickEvent, OnListButtonClick, RoutingStrategies.Bubble);
        }

        // Upload button
        var uploadBtn = this.FindControl<Button>("UploadButton");
        if (uploadBtn != null) uploadBtn.Click += OnUploadClick;

        // Upload folder button
        var uploadFolderBtn = this.FindControl<Button>("UploadFolderButton");
        if (uploadFolderBtn != null) uploadFolderBtn.Click += OnUploadFolderClick;

        // New folder button
        var newFolderBtn = this.FindControl<Button>("NewFolderButton");
        if (newFolderBtn != null) newFolderBtn.Click += OnNewFolderClick;
    }

    private async void OnFileListDoubleTapped(object? sender, Avalonia.Input.TappedEventArgs e)
    {
        if (ViewModel?.SelectedFile is { IsDirectory: true } dir)
        {
            await ViewModel.LoadFilesAsync(dir.Path);
        }
    }

    private async void OnListButtonClick(object? sender, RoutedEventArgs e)
    {
        if (e.Source is Button btn && btn.Tag is FileItem item)
        {
            var vm = ViewModel;
            if (vm == null) return;

            try
            {
                switch (btn.Name)
                {
                    case "DownloadItemBtn":
                        await HandleDownloadAsync(item);
                        break;
                    case "RenameItemBtn":
                        await HandleRenameAsync(item);
                        break;
                    case "DeleteItemBtn":
                        await HandleDeleteAsync(item);
                        break;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[OnListButtonClick] {ex}");
            }
        }
    }

    private async Task HandleDownloadAsync(FileItem item)
    {
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel == null) return;

        if (item.IsDirectory)
        {
            // Download entire directory
            await HandleDownloadDirectoryAsync(item);
        }
        else
        {
            // Download single file
            var folders = await topLevel.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
            {
                Title = $"选择保存位置 - {item.ServerFilename}",
                AllowMultiple = false
            });

            if (folders.Count > 0)
            {
                var localDir = folders[0].TryGetLocalPath();
                if (localDir == null) return;
                ViewModel?.EnqueueDownload(item, localDir);
            }
        }
    }

    private async Task HandleDownloadDirectoryAsync(FileItem dirItem)
    {
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel == null) return;

        // Select local save location
        var folders = await topLevel.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
        {
            Title = $"选择保存位置 - {dirItem.ServerFilename}",
            AllowMultiple = false
        });

        if (folders.Count == 0) return;
        
        var localDir = folders[0].TryGetLocalPath();
        if (localDir == null) return;

        // Create subdirectory for the download
        var targetDir = Path.Combine(localDir, dirItem.ServerFilename);
        Directory.CreateDirectory(targetDir);

        // Start downloading all files in the directory
        _ = ViewModel?.EnqueueDownloadDirectoryAsync(dirItem.Path, targetDir);
    }

    private async Task HandleRenameAsync(FileItem item)
    {
        var dialog = new RenameDialog(item.ServerFilename);
        var topLevel = TopLevel.GetTopLevel(this) as Window;
        if (topLevel == null) return;

        var newName = await dialog.ShowDialog<string?>(topLevel);
        if (!string.IsNullOrWhiteSpace(newName) && newName != item.ServerFilename)
        {
            await ViewModel!.RenameFileAsync(item, newName);
        }
    }

    private async Task HandleDeleteAsync(FileItem item)
    {
        var dialog = new ConfirmDialog(
            "确认删除",
            $"确定要删除 \"{item.ServerFilename}\" 吗？此操作不可撤销。");
        var topLevel = TopLevel.GetTopLevel(this) as Window;
        if (topLevel == null) return;

        var result = await dialog.ShowDialog<bool>(topLevel);
        if (result)
        {
            await ViewModel!.DeleteAsync(item);
        }
    }

    private async void OnUploadClick(object? sender, RoutedEventArgs e)
    {
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel == null) return;

        try
        {
            var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "选择要上传的文件",
                AllowMultiple = true
            });

            foreach (var file in files)
            {
                var localPath = file.TryGetLocalPath();
                if (localPath != null)
                    ViewModel?.EnqueueUpload(localPath);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[OnUploadClick] {ex}");
        }
    }

    private async void OnUploadFolderClick(object? sender, RoutedEventArgs e)
    {
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel == null) return;

        try
        {
            var folders = await topLevel.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
            {
                Title = "选择要上传的目录",
                AllowMultiple = false
            });

            if (folders.Count == 0) return;

            var localPath = folders[0].TryGetLocalPath();
            if (localPath == null) return;

            // Confirm upload
            var confirmDialog = new ConfirmDialog(
                "确认上传目录",
                $"确定要上传目录 \"{Path.GetFileName(localPath)}\" 及其所有内容到当前位置吗？");
            
            var window = TopLevel.GetTopLevel(this) as Window;
            if (window == null) return;

            var confirmed = await confirmDialog.ShowDialog<bool>(window);
            if (confirmed)
            {
                ViewModel?.EnqueueUploadDirectory(localPath);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[OnUploadFolderClick] {ex}");
        }
    }

    private async void OnNewFolderClick(object? sender, RoutedEventArgs e)
    {
        var dialog = new InputDialog("新建文件夹", "请输入文件夹名称：", "新建文件夹");
        var topLevel = TopLevel.GetTopLevel(this) as Window;
        if (topLevel == null) return;

        var name = await dialog.ShowDialog<string?>(topLevel);
        if (!string.IsNullOrWhiteSpace(name))
        {
            await ViewModel!.CreateDirectoryAsync(name);
        }
    }
}

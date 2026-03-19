using System;
using System.IO;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BaiduPanClient.Core.Helpers;
using BaiduPanClient.Core.Models;
using BaiduPanClient.Core.Services;

namespace BaiduPanClient.Desktop.ViewModels;

public partial class UserViewModel : ViewModelBase
{
    private readonly IBaiduPanService _panService;
    private readonly AppSettings _settings;
    private readonly Action _onLogout;
    private readonly Func<string, string, Task<string?>>? _pickFolderAsync;

    [ObservableProperty]
    private UserInfo? _userInfo;

    [ObservableProperty]
    private QuotaInfo? _quotaInfo;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _downloadPath = string.Empty;

    [ObservableProperty]
    private string _uploadPath = string.Empty;

    public UserViewModel(IBaiduPanService panService, AppSettings settings, Action onLogout, Func<string, string, Task<string?>>? pickFolderAsync = null)
    {
        _panService = panService;
        _settings = settings;
        _onLogout = onLogout;
        _pickFolderAsync = pickFolderAsync;
        
        DownloadPath = _settings.DefaultDownloadPath;
        UploadPath = _settings.DefaultUploadPath;
    }

    public async Task LoadAsync()
    {
        IsLoading = true;
        try
        {
            var userTask = _panService.GetUserInfoAsync();
            var quotaTask = _panService.GetQuotaAsync();
            await Task.WhenAll(userTask, quotaTask);
            UserInfo = await userTask;
            QuotaInfo = await quotaTask;
        }
        catch { /* ignore */ }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task RefreshAsync() => await LoadAsync();

    [RelayCommand]
    private void Logout()
    {
        _settings.AccessToken = string.Empty;
        _settings.RefreshToken = string.Empty;
        SettingsHelper.Save(_settings);
        _onLogout();
    }

    [RelayCommand]
    private async Task SelectDownloadPathAsync()
    {
        if (_pickFolderAsync == null) return;
        
        var result = await _pickFolderAsync("选择下载目录", DownloadPath);
        if (!string.IsNullOrEmpty(result))
        {
            DownloadPath = result;
            _settings.DefaultDownloadPath = result;
            SettingsHelper.Save(_settings);
        }
    }

    [RelayCommand]
    private async Task SelectUploadPathAsync()
    {
        if (_pickFolderAsync == null) return;
        
        var result = await _pickFolderAsync("选择上传目录", UploadPath);
        if (!string.IsNullOrEmpty(result))
        {
            UploadPath = result;
            _settings.DefaultUploadPath = result;
            SettingsHelper.Save(_settings);
        }
    }

    [RelayCommand]
    private void OpenDownloadPath()
    {
        try
        {
            if (Directory.Exists(DownloadPath))
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = DownloadPath,
                    UseShellExecute = true
                });
            }
        }
        catch { /* ignore */ }
    }

    [RelayCommand]
    private void OpenUploadPath()
    {
        try
        {
            if (Directory.Exists(UploadPath))
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = UploadPath,
                    UseShellExecute = true
                });
            }
        }
        catch { /* ignore */ }
    }
}

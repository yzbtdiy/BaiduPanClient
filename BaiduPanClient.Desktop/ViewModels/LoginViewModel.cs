using System;
using System.Diagnostics;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BaiduPanClient.Core.Helpers;
using BaiduPanClient.Core.Models;

namespace BaiduPanClient.Desktop.ViewModels;

public partial class LoginViewModel : ViewModelBase
{
    private readonly AppSettings _settings;
    private readonly Action<AppSettings> _onLoginSuccess;

    [ObservableProperty]
    private string _appId = string.Empty;

    [ObservableProperty]
    private string _appKey = string.Empty;

    [ObservableProperty]
    private string _secretKey = string.Empty;

    [ObservableProperty]
    private string _appName = "BaiduPanClient";

    [ObservableProperty]
    private string _accessToken = string.Empty;

    [ObservableProperty]
    private string _statusMessage = "请配置应用信息并登录";

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private bool _hasError;

    [ObservableProperty]
    private string _redirectUri = "oob";

    public LoginViewModel(AppSettings settings, Action<AppSettings> onLoginSuccess)
    {
        _settings = settings;
        _onLoginSuccess = onLoginSuccess;
        AppId = settings.AppId;
        AppKey = settings.AppKey;
        SecretKey = settings.SecretKey;
        AppName = settings.AppName;
        AccessToken = settings.AccessToken;
    }

    [RelayCommand]
    private void OpenAuthorizePage()
    {
        if (string.IsNullOrWhiteSpace(AppKey))
        {
            StatusMessage = "请先填写 AppKey";
            HasError = true;
            return;
        }

        HasError = false;
        var authUrl = $"https://openapi.baidu.com/oauth/2.0/authorize?" +
                      $"response_type=token&client_id={AppKey}" +
                      $"&redirect_uri={Uri.EscapeDataString(RedirectUri)}" +
                      $"&scope=basic,netdisk&display=page";

        Process.Start(new ProcessStartInfo(authUrl) { UseShellExecute = true });
        StatusMessage = "浏览器已打开，请在完成授权后将 access_token 粘贴到下方输入框";
    }

    [RelayCommand]
    private async Task LoginWithTokenAsync()
    {
        if (string.IsNullOrWhiteSpace(AccessToken))
        {
            StatusMessage = "请输入 access_token";
            HasError = true;
            return;
        }

        IsLoading = true;
        HasError = false;
        StatusMessage = "正在验证 token...";

        try
        {
            _settings.AppId = AppId;
            _settings.AppKey = AppKey;
            _settings.SecretKey = SecretKey;
            _settings.AppName = AppName;
            _settings.AccessToken = AccessToken;
            _settings.TokenExpireTime = DateTime.Now.AddDays(30); // token typically valid for 30 days

            SettingsHelper.Save(_settings);
            StatusMessage = "登录成功！";
            await Task.Delay(300);
            _onLoginSuccess(_settings);
        }
        catch (Exception ex)
        {
            StatusMessage = $"登录失败: {ex.Message}";
            HasError = true;
        }
        finally
        {
            IsLoading = false;
        }
    }
}

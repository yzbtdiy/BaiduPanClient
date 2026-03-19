using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BaiduPanClient.Core.Models;
using BaiduPanClient.Core.Services;

namespace BaiduPanClient.Desktop.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    [ObservableProperty]
    private ViewModelBase _currentPage = null!;

    [ObservableProperty]
    private bool _isLoggedIn;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsFilesPageActive))]
    [NotifyPropertyChangedFor(nameof(IsTransferPageActive))]
    [NotifyPropertyChangedFor(nameof(IsUserPageActive))]
    private int _selectedNavIndex;

    public bool IsFilesPageActive => SelectedNavIndex == 0;
    public bool IsTransferPageActive => SelectedNavIndex == 1;
    public bool IsUserPageActive => SelectedNavIndex == 2;

    private readonly IBaiduPanService? _panService;
    private readonly ITransferManager? _transferManager;
    private readonly AppSettings _settings;
    private readonly Func<string, string, Task<string?>>? _pickFolderAsync;

    private FileListViewModel? _fileListVm;
    private UserViewModel? _userVm;
    private TransferViewModel? _transferVm;

    public FileListViewModel? FileListVm => _fileListVm;
    public UserViewModel? UserVm => _userVm;
    public TransferViewModel? TransferVm => _transferVm;

    public MainWindowViewModel()
    {
        // Design time
        _settings = new AppSettings();
        CurrentPage = new LoginViewModel(_settings, _ => { });
    }

    public MainWindowViewModel(IBaiduPanService panService, ITransferManager transferManager, AppSettings settings, Func<string, string, Task<string?>>? pickFolderAsync = null)
    {
        _panService = panService;
        _transferManager = transferManager;
        _settings = settings;
        _pickFolderAsync = pickFolderAsync;
        Initialize();
    }

    private void Initialize()
    {
        if (_settings.IsTokenValid)
        {
            ShowMainApp();
        }
        else
        {
            ShowLogin();
        }
    }

    private void ShowLogin()
    {
        IsLoggedIn = false;
        CurrentPage = new LoginViewModel(_settings, OnLoginSuccess);
    }

    private void OnLoginSuccess(AppSettings settings)
    {
        ShowMainApp();
        _ = InitMainAppAsync();
    }

    private void ShowMainApp()
    {
        IsLoggedIn = true;
        _fileListVm = new FileListViewModel(_panService!, _transferManager!, _settings);
        _userVm = new UserViewModel(_panService!, _settings, ShowLogin, _pickFolderAsync);
        _transferVm = new TransferViewModel(_transferManager!);
        CurrentPage = _fileListVm;
        SelectedNavIndex = 0;
    }

    private async Task InitMainAppAsync()
    {
        if (_fileListVm != null)
            await _fileListVm.InitAsync();
        if (_userVm != null)
            await _userVm.LoadAsync();
    }

    public async Task StartAsync()
    {
        if (IsLoggedIn)
            await InitMainAppAsync();
    }

    [RelayCommand]
    private async Task NavigateToFilesAsync()
    {
        if (_fileListVm == null) return;
        SelectedNavIndex = 0;
        CurrentPage = _fileListVm;
        if (_fileListVm.Files.Count == 0)
            await _fileListVm.InitAsync();
    }

    [RelayCommand]
    private void NavigateToTransfer()
    {
        if (_transferVm == null) return;
        SelectedNavIndex = 1;
        CurrentPage = _transferVm;
    }

    [RelayCommand]
    private async Task NavigateToUserAsync()
    {
        if (_userVm == null) return;
        SelectedNavIndex = 2;
        CurrentPage = _userVm;
        await _userVm.LoadAsync();
    }
}

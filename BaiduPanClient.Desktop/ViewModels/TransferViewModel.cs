using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BaiduPanClient.Core.Models;
using BaiduPanClient.Core.Services;

namespace BaiduPanClient.Desktop.ViewModels;

public partial class TransferViewModel : ViewModelBase
{
    private readonly ITransferManager _transferManager;

    public ObservableCollection<UploadTask> UploadTasks => _transferManager.UploadTasks;
    public ObservableCollection<DownloadTask> DownloadTasks => _transferManager.DownloadTasks;

    [ObservableProperty]
    private bool _showUploads = true;

    public TransferViewModel(ITransferManager transferManager)
    {
        _transferManager = transferManager;
    }

    [RelayCommand]
    private void CancelTask(Guid taskId)
    {
        _transferManager.CancelTask(taskId);
    }

    [RelayCommand]
    private void ClearCompleted()
    {
        _transferManager.ClearCompleted();
    }
}

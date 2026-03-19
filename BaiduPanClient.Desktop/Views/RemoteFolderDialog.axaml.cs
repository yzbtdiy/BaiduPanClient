using Avalonia.Controls;
using Avalonia.Interactivity;
using BaiduPanClient.Desktop.ViewModels;

namespace BaiduPanClient.Desktop.Views;

public partial class RemoteFolderDialog : Window
{
    private string? _selectedPath;

    public RemoteFolderDialog()
    {
        InitializeComponent();
    }

    public RemoteFolderDialog(RemoteFolderDialogViewModel viewModel) : this()
    {
        DataContext = viewModel;
        viewModel.OnConfirm += (_, path) =>
        {
            _selectedPath = path;
            Close(_selectedPath);
        };
    }

    private void OnCancelClick(object? sender, RoutedEventArgs e)
    {
        Close(null);
    }
}

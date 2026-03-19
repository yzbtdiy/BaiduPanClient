using Avalonia.Controls;

namespace BaiduPanClient.Desktop.Views;

public partial class ConfirmDialog : Window
{
    public ConfirmDialog() : this(string.Empty, string.Empty) { }

    public ConfirmDialog(string title, string message)
    {
        InitializeComponent();
        Title = title;
        this.FindControl<TextBlock>("TitleText")!.Text = title;
        this.FindControl<TextBlock>("MessageText")!.Text = message;
        this.FindControl<Button>("OkBtn")!.Click += (_, _) => Close(true);
        this.FindControl<Button>("CancelBtn")!.Click += (_, _) => Close(false);
    }
}

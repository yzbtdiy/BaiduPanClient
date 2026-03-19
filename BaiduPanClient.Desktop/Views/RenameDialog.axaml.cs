using Avalonia.Controls;
using Avalonia.Interactivity;

namespace BaiduPanClient.Desktop.Views;

public partial class RenameDialog : Window
{
    public RenameDialog() : this(string.Empty) { }

    public RenameDialog(string currentName)
    {
        InitializeComponent();

        var nameBox = this.FindControl<TextBox>("NameBox")!;
        nameBox.Text = currentName;
        nameBox.SelectAll();

        this.FindControl<Button>("OkBtn")!.Click += (_, _) =>
        {
            Close(nameBox.Text);
        };
        this.FindControl<Button>("CancelBtn")!.Click += (_, _) =>
        {
            Close(null);
        };

        nameBox.KeyDown += (_, e) =>
        {
            if (e.Key == Avalonia.Input.Key.Return)
                Close(nameBox.Text);
            else if (e.Key == Avalonia.Input.Key.Escape)
                Close(null);
        };
    }
}

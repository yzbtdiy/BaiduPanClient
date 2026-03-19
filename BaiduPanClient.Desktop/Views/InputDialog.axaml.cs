using Avalonia.Controls;

namespace BaiduPanClient.Desktop.Views;

public partial class InputDialog : Window
{
    public InputDialog() : this(string.Empty, string.Empty, string.Empty) { }

    public InputDialog(string title, string label, string defaultValue = "")
    {
        InitializeComponent();
        Title = title;
        this.FindControl<TextBlock>("TitleText")!.Text = title;
        this.FindControl<TextBlock>("LabelText")!.Text = label;
        var inputBox = this.FindControl<TextBox>("InputBox")!;
        inputBox.Text = defaultValue;
        inputBox.SelectAll();

        this.FindControl<Button>("OkBtn")!.Click += (_, _) => Close(inputBox.Text);
        this.FindControl<Button>("CancelBtn")!.Click += (_, _) => Close(null);
        inputBox.KeyDown += (_, e) =>
        {
            if (e.Key == Avalonia.Input.Key.Return) Close(inputBox.Text);
            else if (e.Key == Avalonia.Input.Key.Escape) Close(null);
        };
    }
}

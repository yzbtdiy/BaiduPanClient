using System;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using Avalonia.Platform.Storage;
using BaiduPanClient.Core.Helpers;
using BaiduPanClient.Core.Services;
using BaiduPanClient.Desktop.ViewModels;
using BaiduPanClient.Desktop.Views;
using Microsoft.Extensions.DependencyInjection;

namespace BaiduPanClient.Desktop;

public partial class App : Application
{
    public IServiceProvider? Services { get; private set; }
    private Window? _mainWindow;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var settings = SettingsHelper.Load();
        var serviceCollection = new ServiceCollection();
        serviceCollection.AddBaiduPanServices(settings);
        Services = serviceCollection.BuildServiceProvider();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            DisableAvaloniaDataAnnotationValidation();

            var panService = Services.GetRequiredService<IBaiduPanService>();
            var transferManager = Services.GetRequiredService<ITransferManager>();

            // Folder picker function
            Func<string, string, Task<string?>> pickFolderAsync = async (title, suggestedPath) =>
            {
                if (_mainWindow == null) return null;
                
                var storageProvider = _mainWindow.StorageProvider;
                if (!storageProvider.CanPickFolder) return null;

                var options = new FolderPickerOpenOptions
                {
                    Title = title,
                    AllowMultiple = false
                };

                if (!string.IsNullOrEmpty(suggestedPath) && System.IO.Directory.Exists(suggestedPath))
                {
                    try
                    {
                        var folder = await storageProvider.TryGetFolderFromPathAsync(suggestedPath);
                        if (folder != null)
                        {
                            options.SuggestedStartLocation = folder;
                        }
                    }
                    catch { /* ignore */ }
                }

                var result = await storageProvider.OpenFolderPickerAsync(options);
                return result.Count > 0 ? result[0].Path.LocalPath : null;
            };

            var mainVm = new MainWindowViewModel(panService, transferManager, settings, pickFolderAsync);
            var mainWindow = new MainWindow { DataContext = mainVm };
            _mainWindow = mainWindow;
            desktop.MainWindow = mainWindow;
            mainWindow.Loaded += async (_, _) => await mainVm.StartAsync();
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void DisableAvaloniaDataAnnotationValidation()
    {
        var dataValidationPluginsToRemove =
            BindingPlugins.DataValidators.OfType<DataAnnotationsValidationPlugin>().ToArray();
        foreach (var plugin in dataValidationPluginsToRemove)
            BindingPlugins.DataValidators.Remove(plugin);
    }
}

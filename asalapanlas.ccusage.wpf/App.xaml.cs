using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Markup;
using Asalapanlas.CcUsage.Application.Interfaces;
using Asalapanlas.CcUsage.Infrastructure.Services;
using Asalapanlas.CcUsage.Wpf.Services;
using Asalapanlas.CcUsage.Wpf.ViewModels;
using Asalapanlas.CcUsage.Wpf.Views;

namespace Asalapanlas.CcUsage.Wpf;

// Composition root, wired manually the same way as the DuplicateFinder app.
public partial class App : System.Windows.Application
{
    /// <summary>Config is read from the folder next to the executable, so it can be edited without rebuilding.</summary>
    public static string ConfigPath => Path.Combine(AppContext.BaseDirectory, "ccusage.config.json");

    private ThemeService? _theme;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // XAML StringFormat uses the element's Language (en-US by default). Set it to the system culture so
        // numbers in XAML use the same separators as the numbers built in code.
        FrameworkElement.LanguageProperty.OverrideMetadata(
            typeof(FrameworkElement),
            new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(CultureInfo.CurrentCulture.IetfLanguageTag)));

        DispatcherUnhandledException += (_, args) =>
        {
            MessageBox.Show($"Unexpected error: {args.Exception.Message}", "CcUsage", MessageBoxButton.OK, MessageBoxImage.Error);
            args.Handled = true;
        };

        _theme = new ThemeService();
        _theme.Initialize();

        var runner = new ProcessRunner();
        var reports = new UsageReportService();
        var installer = new CcUsageInstaller(runner, CcUsageInstaller.DefaultInstallDirectory);
        var scanService = new UsageScanService(installer, new CcUsageCommandBuilder(), runner, reports, new CommandCodeUsageService());

        var viewModel = new MainViewModel(
            scanService,
            reports,
            new CcUsageConfigLoader(),
            new FileDialogService(),
            _theme,
            ConfigPath);

        var window = new MainWindow { DataContext = viewModel };
        MainWindow = window;
        window.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _theme?.Dispose();
        base.OnExit(e);
    }
}

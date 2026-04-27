using System;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using NexusTrainer.Services;
using NexusTrainer.ViewModels;
using NexusTrainer.Views;

namespace NexusTrainer;

/// <summary>
/// Точка входа WPF-приложения. Настраивает DI-контейнер и запускает главное окно.
/// </summary>
public partial class App : Application
{
    public static IServiceProvider Services { get; private set; } = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Настраиваем контейнер зависимостей
        var services = new ServiceCollection();
        ConfigureServices(services);
        Services = services.BuildServiceProvider();

        // Показываем SplashScreen на 2.5 секунды
        var splash = new Views.SplashScreen();
        splash.Show();

        var timer = new System.Windows.Threading.DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(2500)
        };
        timer.Tick += (s, _) =>
        {
            timer.Stop();
            var main = Services.GetRequiredService<MainWindow>();
            main.DataContext = Services.GetRequiredService<MainViewModel>();
            main.Show();
            MainWindow = main;
            splash.Close();
        };
        timer.Start();
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        // Сервисы
        services.AddSingleton<ILogService, LogService>();
        services.AddSingleton<IMemoryService, MemoryService>();
        services.AddSingleton<IProcessScannerService, ProcessScannerService>();
        services.AddSingleton<IHotkeyService, HotkeyService>();
        services.AddSingleton<IOverlayService, OverlayService>();
        services.AddSingleton<IProfileService, ProfileService>();
        services.AddSingleton<INotificationService, NotificationService>();
        services.AddSingleton<IDemoDataService, DemoDataService>();

        // ViewModels
        services.AddSingleton<MainViewModel>();
        services.AddSingleton<ConnectionViewModel>();
        services.AddSingleton<CheatsViewModel>();
        services.AddSingleton<OverlaySettingsViewModel>();
        services.AddSingleton<HotkeysViewModel>();
        services.AddSingleton<ProfilesViewModel>();
        services.AddSingleton<LogViewModel>();
        services.AddSingleton<SettingsViewModel>();

        // Окна
        services.AddSingleton<MainWindow>();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        if (Services is IDisposable d)
            d.Dispose();
        base.OnExit(e);
    }
}

using System.Windows;
using System.Windows.Input;
using Microsoft.Extensions.DependencyInjection;
using NexusTrainer.Services;

namespace NexusTrainer.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        // После инициализации окна привязываем HotkeyService к HwndSource, чтобы
        // он получил WM_HOTKEY сообщения и мог регистрировать глобальные комбинации.
        Loaded += (_, _) =>
        {
            if (App.Services is not null)
            {
                var hotkey = App.Services.GetRequiredService<IHotkeyService>();
                hotkey.Bind(this);
            }
        };
    }

    private void Header_MouseDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton == MouseButton.Left) DragMove();
    }

    private void Minimize_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;

    private void Maximize_Click(object sender, RoutedEventArgs e)
        => WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}

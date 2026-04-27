using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace NexusTrainer.Services;

public enum ToastType { Info, Success, Warning, Error }

public interface INotificationService
{
    void Show(string message, ToastType type = ToastType.Info);
}

/// <summary>
/// Простые toast-уведомления в правом нижнем углу.
/// Создаёт Popup-окно без хрома, с slide-in анимацией и автофейдом.
/// </summary>
public sealed class NotificationService : INotificationService
{
    public void Show(string message, ToastType type = ToastType.Info)
    {
        var app = Application.Current;
        if (app is null) return;

        app.Dispatcher.BeginInvoke(new Action(() =>
        {
            var toast = CreateToastWindow(message, type);
            toast.Show();

            // Через 3 секунды fade-out и закрытие
            var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(3) };
            timer.Tick += (_, _) =>
            {
                timer.Stop();
                var anim = new DoubleAnimation(0, TimeSpan.FromMilliseconds(400));
                anim.Completed += (_, _) => toast.Close();
                toast.BeginAnimation(UIElement.OpacityProperty, anim);
            };
            timer.Start();
        }));
    }

    private static Window CreateToastWindow(string message, ToastType type)
    {
        var (accent, glyph) = type switch
        {
            ToastType.Success => ("#FF39FF14", "✓"),
            ToastType.Warning => ("#FFFF6B35", "⚠"),
            ToastType.Error => ("#FFFF2D5F", "✕"),
            _ => ("#FF00D4FF", "ℹ")
        };

        var border = new Border
        {
            Background = (Brush)new BrushConverter().ConvertFromString("#EE0F0F1A")!,
            BorderBrush = (Brush)new BrushConverter().ConvertFromString(accent)!,
            BorderThickness = new Thickness(1, 1, 1, 1),
            CornerRadius = new CornerRadius(3),
            Padding = new Thickness(16, 12, 16, 12),
            Effect = new System.Windows.Media.Effects.DropShadowEffect
            {
                Color = (Color)ColorConverter.ConvertFromString(accent)!,
                BlurRadius = 16,
                ShadowDepth = 0,
                Opacity = 0.8
            }
        };

        var sp = new StackPanel { Orientation = Orientation.Horizontal };
        sp.Children.Add(new TextBlock
        {
            Text = glyph,
            Foreground = (Brush)new BrushConverter().ConvertFromString(accent)!,
            FontSize = 18,
            FontWeight = FontWeights.Bold,
            Margin = new Thickness(0, 0, 12, 0),
            VerticalAlignment = VerticalAlignment.Center
        });
        sp.Children.Add(new TextBlock
        {
            Text = message,
            Foreground = (Brush)new BrushConverter().ConvertFromString("#FFE8E8F0")!,
            FontSize = 13,
            VerticalAlignment = VerticalAlignment.Center
        });
        border.Child = sp;

        var w = new Window
        {
            WindowStyle = WindowStyle.None,
            AllowsTransparency = true,
            Background = Brushes.Transparent,
            ShowInTaskbar = false,
            Topmost = true,
            SizeToContent = SizeToContent.WidthAndHeight,
            Content = border,
            Opacity = 0
        };

        w.Loaded += (_, _) =>
        {
            var wa = SystemParameters.WorkArea;
            w.Left = wa.Right - w.ActualWidth - 20;
            w.Top = wa.Bottom - w.ActualHeight - 20;

            var fade = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(300));
            w.BeginAnimation(UIElement.OpacityProperty, fade);
        };

        return w;
    }
}

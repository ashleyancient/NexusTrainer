using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace NexusTrainer.Views;

public partial class SplashScreen : Window
{
    private readonly DispatcherTimer _particleTimer;
    private readonly Random _rng = new();

    public SplashScreen()
    {
        InitializeComponent();

        // Анимируем прогресс-бар на всю ширину за 2.5 сек
        Loaded += (_, _) =>
        {
            var anim = new DoubleAnimation(0, 280, TimeSpan.FromMilliseconds(2500))
            {
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut }
            };
            ProgressBar.BeginAnimation(WidthProperty, anim);
        };

        // Частицы
        _particleTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(80) };
        _particleTimer.Tick += (_, _) => SpawnParticle();
        _particleTimer.Start();

        Closed += (_, _) => _particleTimer.Stop();
    }

    private void SpawnParticle()
    {
        var dot = new Ellipse
        {
            Width = _rng.Next(2, 5),
            Height = _rng.Next(2, 5),
            Fill = (Brush)(TryFindResource("AccentCyanBrush") ?? Brushes.Cyan),
            Opacity = 0.7
        };
        double x = _rng.NextDouble() * 620;
        System.Windows.Controls.Canvas.SetLeft(dot, x);
        System.Windows.Controls.Canvas.SetTop(dot, 420);
        ParticleCanvas.Children.Add(dot);

        var moveUp = new DoubleAnimation(420, -20, TimeSpan.FromMilliseconds(_rng.Next(1200, 2400)));
        var fade = new DoubleAnimation(0.7, 0, TimeSpan.FromMilliseconds(_rng.Next(1200, 2400)));
        moveUp.Completed += (_, _) => ParticleCanvas.Children.Remove(dot);
        dot.BeginAnimation(System.Windows.Controls.Canvas.TopProperty, moveUp);
        dot.BeginAnimation(OpacityProperty, fade);
    }
}

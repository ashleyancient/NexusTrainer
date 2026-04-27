using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace NexusTrainer.Controls;

/// <summary>
/// Кастомный ToggleSwitch: прямоугольная дорожка + круглый thumb + анимация 200мс.
/// Используется вместо стандартного CheckBox в карточках читов и настройках.
/// </summary>
public sealed class ToggleSwitch : ToggleButton
{
    static ToggleSwitch()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(ToggleSwitch),
            new FrameworkPropertyMetadata(typeof(ToggleSwitch)));
    }

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        UpdateVisualState(false);
    }

    protected override void OnToggle()
    {
        base.OnToggle();
        UpdateVisualState(true);
    }

    private void UpdateVisualState(bool animate)
    {
        if (GetTemplateChild("PART_Thumb") is not Ellipse thumb) return;
        if (GetTemplateChild("PART_Track") is not Border track) return;

        double to = IsChecked == true ? 22 : 2;
        var brushOn = (Brush?)Application.Current?.TryFindResource("AccentCyanBrush") ?? Brushes.Cyan;
        var brushOff = (Brush?)Application.Current?.TryFindResource("BorderStrongBrush") ?? Brushes.Gray;
        track.Background = IsChecked == true ? brushOn : brushOff;

        if (animate)
        {
            var anim = new DoubleAnimation(to, new System.Windows.Duration(System.TimeSpan.FromMilliseconds(200)))
            {
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };
            thumb.BeginAnimation(Canvas.LeftProperty, anim);
        }
        else Canvas.SetLeft(thumb, to);

        if (IsChecked == true)
        {
            thumb.Effect = new System.Windows.Media.Effects.DropShadowEffect
            {
                Color = Color.FromRgb(0x00, 0xD4, 0xFF),
                BlurRadius = 12, ShadowDepth = 0, Opacity = 0.8
            };
        }
        else thumb.Effect = null;
    }
}

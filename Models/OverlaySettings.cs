using CommunityToolkit.Mvvm.ComponentModel;

namespace NexusTrainer.Models;

public enum OverlayPosition
{
    TopLeft,
    TopRight,
    BottomLeft,
    BottomRight,
    Center
}

public partial class OverlaySettings : ObservableObject
{
    [ObservableProperty] private bool _isVisible;
    [ObservableProperty] private OverlayPosition _position = OverlayPosition.TopRight;
    [ObservableProperty] private double _opacity = 0.85;
    [ObservableProperty] private int _fontSize = 14;
    [ObservableProperty] private string _fontColorHex = "#00D4FF";
    [ObservableProperty] private bool _showHealth = true;
    [ObservableProperty] private bool _showMoney = true;
    [ObservableProperty] private bool _showFps = true;
    [ObservableProperty] private bool _showTimer = true;
    [ObservableProperty] private string _customText = "NEXUS TRAINER // ACTIVE";
}

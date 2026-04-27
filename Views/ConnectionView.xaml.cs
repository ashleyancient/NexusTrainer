using System.Windows.Controls;
using Microsoft.Extensions.DependencyInjection;
using NexusTrainer.ViewModels;

namespace NexusTrainer.Views;

public partial class ConnectionView : UserControl
{
    public ConnectionView()
    {
        InitializeComponent();
        if (App.Services is not null)
            DataContext = App.Services.GetRequiredService<ConnectionViewModel>();
    }
}

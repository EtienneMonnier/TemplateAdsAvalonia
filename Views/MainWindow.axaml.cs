using Avalonia.Controls;
using TemplateAdsAvalonia.ViewModels;

namespace TemplateAdsAvalonia.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel();
    }
}

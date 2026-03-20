using DaLang.ReportCreate.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace DaLang.ReportCreate.Views;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        this.DataContext = App.Current.Services.GetService<MainWindowViewModel>();
    }
}
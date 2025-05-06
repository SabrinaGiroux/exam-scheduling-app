using Avalonia.Controls;
using DawsonExamScheduler.ViewModels;

namespace DawsonExamScheduler.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel();

    }
}
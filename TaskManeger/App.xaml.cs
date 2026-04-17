using System.Windows;
using TaskManeger.Services;
using TaskManeger.ViewModels;

namespace TaskManeger;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var dataService = new JsonDataService();
        var viewModel = new MainViewModel(dataService);
        var mainWindow = new MainWindow
        {
            DataContext = viewModel
        };
        mainWindow.Show();
    }
}

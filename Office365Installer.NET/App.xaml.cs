using System.Configuration;
using System.Data;
using System.Windows;

namespace Office365Installer.NET;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        
        var mainWindow = new MainWindow
        {
            ResizeMode = ResizeMode.NoResize
        };
        MainWindow = mainWindow;
        mainWindow.Show();
    }
}
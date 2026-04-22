using System.Windows;
using PoharnyiWpf.Views;

namespace PoharnyiWpf;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        var loginWindow = new LoginWindow();
        loginWindow.Show();
    }
}

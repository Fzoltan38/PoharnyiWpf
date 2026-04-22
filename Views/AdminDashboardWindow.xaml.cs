using System.Windows;
using PoharnyiWpf.Services;
using PoharnyiWpf.ViewModels;

namespace PoharnyiWpf.Views;

public partial class AdminDashboardWindow : Window
{
    public AdminDashboardWindow()
    {
        DataContext = new AdminDashboardViewModel(new DialogService());
        InitializeComponent();
    }

    private void LogoutButton_Click(object sender, RoutedEventArgs e)
    {
        var loginWindow = new LoginWindow();
        loginWindow.Show();
        Close();
    }
}

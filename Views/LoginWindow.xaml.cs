using System.Windows;
using PoharnyiWpf.Services;
using PoharnyiWpf.ViewModels;

namespace PoharnyiWpf.Views;

public partial class LoginWindow : Window
{
    private readonly LoginViewModel _vm;

    public LoginWindow()
    {
        _vm = new LoginViewModel(new AuthenticationService());
        _vm.LoginSucceeded += OnLoginSucceeded;
        DataContext = _vm;
        InitializeComponent();
    }

    private async void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        await _vm.LoginAsync(pbPassword.Password);
    }

    private void OnLoginSucceeded()
    {
        var dashboard = new AdminDashboardWindow();
        dashboard.Show();
        Close();
    }
}

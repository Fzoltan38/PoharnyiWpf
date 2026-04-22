using System.Windows;
using PoharnyiWpf.Models;

namespace PoharnyiWpf.Views.Dialogs;

public partial class EditUserdataDialog : Window
{
    public Userdata      EditItem    { get; private set; }
    public List<string>  Szerepkorok { get; } = ["USER", "ADMIN"];
    public string?       NewPassword => pbNewPassword.Password.Length > 0 ? pbNewPassword.Password : null;

    private readonly bool _isNew;

    public EditUserdataDialog(Userdata? item = null)
    {
        _isNew = item == null;
        EditItem = item != null
            ? new Userdata { Id = item.Id, Username = item.Username, Email = item.Email, Password = item.Password, Szerepkor = item.Szerepkor }
            : new Userdata { Szerepkor = "USER" };

        Title = _isNew ? "Új felhasználó" : "Felhasználó szerkesztése";
        InitializeComponent();
        DataContext = this;
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(EditItem.Username))
        {
            MessageBox.Show("A felhasználónév kitöltése kötelező.", "Hiányzó adat",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            tbUsername.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(EditItem.Email))
        {
            MessageBox.Show("Az email cím kitöltése kötelező.", "Hiányzó adat",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            tbEmail.Focus();
            return;
        }

        if (_isNew && pbNewPassword.Password.Length == 0)
        {
            MessageBox.Show("Új felhasználónál a jelszó megadása kötelező.", "Hiányzó adat",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            pbNewPassword.Focus();
            return;
        }

        DialogResult = true;
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }
}

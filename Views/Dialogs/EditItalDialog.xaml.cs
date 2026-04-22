using System.Windows;
using PoharnyiWpf.Models;

namespace PoharnyiWpf.Views.Dialogs;

public partial class EditItalDialog : Window
{
    public Ital EditItem { get; private set; }

    public EditItalDialog(Ital? item = null)
    {
        EditItem = item != null
            ? new Ital { Id = item.Id, Nev = item.Nev, Ar = item.Ar, Leiras = item.Leiras, KepUrl = item.KepUrl }
            : new Ital();

        Title = item != null ? "Ital szerkesztése" : "Új ital";
        InitializeComponent();
        DataContext = this;
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(EditItem.Nev))
        {
            MessageBox.Show("A megnevezés kitöltése kötelező.", "Hiányzó adat",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            tbNev.Focus();
            return;
        }

        if (!int.TryParse(tbAr.Text, out int ar) || ar < 0)
        {
            MessageBox.Show("Az ár érvényes, nemnegatív egész szám legyen.", "Hibás adat",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            tbAr.Focus();
            return;
        }

        EditItem.Ar = ar;
        DialogResult = true;
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }
}

using System.Windows;
using PoharnyiWpf.Models;

namespace PoharnyiWpf.Views.Dialogs;

public partial class EditRendelesDialog : Window
{
    public Rendeles EditItem { get; private set; }

    public EditRendelesDialog(Rendeles? item = null)
    {
        EditItem = item != null
            ? new Rendeles { Id = item.Id, RendelesIdeje = item.RendelesIdeje, Vegosszeg = item.Vegosszeg, Tartalom = item.Tartalom }
            : new Rendeles { RendelesIdeje = DateTime.Now };

        Title = item != null ? "Rendelés szerkesztése" : "Új rendelés";
        InitializeComponent();
        DataContext = this;
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(tbVegosszeg.Text, out int vegosszeg) || vegosszeg < 0)
        {
            MessageBox.Show("A végösszeg érvényes nemnegatív szám legyen.", "Hibás adat",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            tbVegosszeg.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(EditItem.Tartalom))
        {
            MessageBox.Show("A tartalom mező kitöltése kötelező.", "Hiányzó adat",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            tbTartalom.Focus();
            return;
        }

        EditItem.Vegosszeg = vegosszeg;
        DialogResult       = true;
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }
}

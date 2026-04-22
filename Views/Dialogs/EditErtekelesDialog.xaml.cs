using System.Windows;
using PoharnyiWpf.Models;

namespace PoharnyiWpf.Views.Dialogs;

public partial class EditErtekelesDialog : Window
{
    public Ertekeles EditItem { get; private set; }

    public EditErtekelesDialog(Ertekeles? item = null)
    {
        EditItem = item != null
            ? new Ertekeles { Id = item.Id, ItalId = item.ItalId, Csillag = item.Csillag, Komment = item.Komment, Datum = item.Datum }
            : new Ertekeles { Csillag = 5 };

        Title = item != null ? "Értékelés szerkesztése" : "Új értékelés";
        InitializeComponent();
        DataContext = this;
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(tbItalId.Text, out int italId) || italId <= 0)
        {
            MessageBox.Show("Az Ital ID érvényes pozitív szám legyen.", "Hibás adat",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            tbItalId.Focus();
            return;
        }

        if (!int.TryParse(tbCsillag.Text, out int csillag) || csillag < 1 || csillag > 5)
        {
            MessageBox.Show("A csillag értéke 1 és 5 között kell legyen.", "Hibás adat",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            tbCsillag.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(EditItem.Komment))
        {
            MessageBox.Show("A komment kitöltése kötelező.", "Hiányzó adat",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            tbKomment.Focus();
            return;
        }

        EditItem.ItalId  = italId;
        EditItem.Csillag = csillag;
        DialogResult     = true;
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }
}

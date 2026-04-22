using System.Windows;
using PoharnyiWpf.Models;
using PoharnyiWpf.Views.Dialogs;

namespace PoharnyiWpf.Services;

public class DialogService : IDialogService
{
    public Ital? ShowItalDialog(Ital? item = null)
    {
        var dlg = new EditItalDialog(item) { Owner = Application.Current.MainWindow };
        return dlg.ShowDialog() == true ? dlg.EditItem : null;
    }

    public Ertekeles? ShowErtekelesDialog(Ertekeles? item = null)
    {
        var dlg = new EditErtekelesDialog(item) { Owner = Application.Current.MainWindow };
        return dlg.ShowDialog() == true ? dlg.EditItem : null;
    }

    public Rendeles? ShowRendelesDialog(Rendeles? item = null)
    {
        var dlg = new EditRendelesDialog(item) { Owner = Application.Current.MainWindow };
        return dlg.ShowDialog() == true ? dlg.EditItem : null;
    }

    public (Userdata user, string? newPassword)? ShowUserdataDialog(Userdata? item = null)
    {
        var dlg = new EditUserdataDialog(item) { Owner = Application.Current.MainWindow };
        if (dlg.ShowDialog() != true) return null;
        return (dlg.EditItem, dlg.NewPassword);
    }

    public bool ConfirmDelete(string name) =>
        MessageBox.Show(
            $"Biztosan törli: \"{name}\"?",
            "Törlés megerősítése",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning) == MessageBoxResult.Yes;
}

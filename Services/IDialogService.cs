using PoharnyiWpf.Models;

namespace PoharnyiWpf.Services;

public interface IDialogService
{
    Ital?      ShowItalDialog(Ital? item = null);
    Ertekeles? ShowErtekelesDialog(Ertekeles? item = null);
    Rendeles?  ShowRendelesDialog(Rendeles? item = null);

    /// <summary>Returns the edited user and optional new plain-text password.</summary>
    (Userdata user, string? newPassword)? ShowUserdataDialog(Userdata? item = null);

    bool ConfirmDelete(string name);
}

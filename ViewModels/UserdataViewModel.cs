using System.Collections.ObjectModel;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using PoharnyiWpf.Data;
using PoharnyiWpf.Helpers;
using PoharnyiWpf.Models;
using PoharnyiWpf.Services;

namespace PoharnyiWpf.ViewModels;

public class UserdataViewModel : BaseViewModel
{
    private readonly IDialogService _dialogs;

    private ObservableCollection<Userdata> _items = [];
    private Userdata? _selectedItem;
    private string    _statusMessage = string.Empty;
    private bool      _isLoading;

    public ObservableCollection<Userdata> Items
    {
        get => _items;
        set => SetProperty(ref _items, value);
    }

    public Userdata? SelectedItem
    {
        get => _selectedItem;
        set => SetProperty(ref _selectedItem, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    public AsyncRelayCommand LoadCommand   { get; }
    public AsyncRelayCommand AddCommand    { get; }
    public AsyncRelayCommand EditCommand   { get; }
    public AsyncRelayCommand DeleteCommand { get; }

    public UserdataViewModel(IDialogService dialogs)
    {
        _dialogs = dialogs;

        LoadCommand   = new AsyncRelayCommand(LoadAsync);
        AddCommand    = new AsyncRelayCommand(AddAsync);
        EditCommand   = new AsyncRelayCommand(EditAsync,   () => SelectedItem != null);
        DeleteCommand = new AsyncRelayCommand(DeleteAsync, () => SelectedItem != null);

        _ = LoadAsync();
    }

    private async Task LoadAsync()
    {
        IsLoading     = true;
        StatusMessage = string.Empty;
        try
        {
            await using var db = new AppDbContext();
            var list = await db.Userdata.OrderBy(u => u.Id).ToListAsync();
            Items = new ObservableCollection<Userdata>(list);
        }
        catch (Exception ex)
        {
            StatusMessage = $"Hiba: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task AddAsync()
    {
        var result = _dialogs.ShowUserdataDialog();
        if (result == null) return;

        var (user, newPassword) = result.Value;
        if (!string.IsNullOrEmpty(newPassword))
            user.Password = BCrypt.Net.BCrypt.HashPassword(newPassword);

        try
        {
            await using var db = new AppDbContext();
            db.Userdata.Add(user);
            await db.SaveChangesAsync();
            Items.Add(user);
            SelectedItem  = user;
            StatusMessage = "Felhasználó hozzáadva.";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Mentési hiba: {ex.Message}", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async Task EditAsync()
    {
        if (SelectedItem == null) return;
        var result = _dialogs.ShowUserdataDialog(SelectedItem);
        if (result == null) return;

        var (user, newPassword) = result.Value;
        if (!string.IsNullOrEmpty(newPassword))
            user.Password = BCrypt.Net.BCrypt.HashPassword(newPassword);

        try
        {
            await using var db = new AppDbContext();
            db.Userdata.Update(user);
            await db.SaveChangesAsync();

            var idx = Items.IndexOf(SelectedItem);
            Items.RemoveAt(idx);
            Items.Insert(idx, user);
            SelectedItem  = user;
            StatusMessage = "Felhasználó frissítve.";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Mentési hiba: {ex.Message}", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async Task DeleteAsync()
    {
        if (SelectedItem == null) return;
        if (!_dialogs.ConfirmDelete(SelectedItem.Username)) return;
        try
        {
            await using var db = new AppDbContext();
            db.Userdata.Remove(SelectedItem);
            await db.SaveChangesAsync();
            Items.Remove(SelectedItem);
            SelectedItem  = null;
            StatusMessage = "Felhasználó törölve.";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Törlési hiba: {ex.Message}", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}

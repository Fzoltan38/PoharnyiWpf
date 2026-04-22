using System.Collections.ObjectModel;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using PoharnyiWpf.Data;
using PoharnyiWpf.Helpers;
using PoharnyiWpf.Models;
using PoharnyiWpf.Services;

namespace PoharnyiWpf.ViewModels;

public class RendelesekViewModel : BaseViewModel
{
    private readonly IDialogService _dialogs;

    private ObservableCollection<Rendeles> _items = [];
    private Rendeles? _selectedItem;
    private string    _statusMessage = string.Empty;
    private bool      _isLoading;

    public ObservableCollection<Rendeles> Items
    {
        get => _items;
        set => SetProperty(ref _items, value);
    }

    public Rendeles? SelectedItem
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

    public RendelesekViewModel(IDialogService dialogs)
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
            var list = await db.Rendelesek.OrderBy(r => r.Id).ToListAsync();
            Items = new ObservableCollection<Rendeles>(list);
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
        var result = _dialogs.ShowRendelesDialog();
        if (result == null) return;
        result.RendelesIdeje = DateTime.Now;
        try
        {
            await using var db = new AppDbContext();
            db.Rendelesek.Add(result);
            await db.SaveChangesAsync();
            Items.Add(result);
            SelectedItem  = result;
            StatusMessage = "Rendelés hozzáadva.";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Mentési hiba: {ex.Message}", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async Task EditAsync()
    {
        if (SelectedItem == null) return;
        var result = _dialogs.ShowRendelesDialog(SelectedItem);
        if (result == null) return;
        try
        {
            await using var db = new AppDbContext();
            db.Rendelesek.Update(result);
            await db.SaveChangesAsync();

            var idx = Items.IndexOf(SelectedItem);
            Items.RemoveAt(idx);
            Items.Insert(idx, result);
            SelectedItem  = result;
            StatusMessage = "Rendelés frissítve.";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Mentési hiba: {ex.Message}", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async Task DeleteAsync()
    {
        if (SelectedItem == null) return;
        if (!_dialogs.ConfirmDelete($"#{SelectedItem.Id}")) return;
        try
        {
            await using var db = new AppDbContext();
            db.Rendelesek.Remove(SelectedItem);
            await db.SaveChangesAsync();
            Items.Remove(SelectedItem);
            SelectedItem  = null;
            StatusMessage = "Rendelés törölve.";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Törlési hiba: {ex.Message}", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}

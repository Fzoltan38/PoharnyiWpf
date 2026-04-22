using System.Collections.ObjectModel;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using PoharnyiWpf.Data;
using PoharnyiWpf.Helpers;
using PoharnyiWpf.Models;
using PoharnyiWpf.Services;

namespace PoharnyiWpf.ViewModels;

public class ItalokViewModel : BaseViewModel
{
    private readonly IDialogService _dialogs;

    private ObservableCollection<Ital> _items = [];
    private Ital?  _selectedItem;
    private string _statusMessage = string.Empty;
    private bool   _isLoading;

    public ObservableCollection<Ital> Items
    {
        get => _items;
        set => SetProperty(ref _items, value);
    }

    public Ital? SelectedItem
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

    public ItalokViewModel(IDialogService dialogs)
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
        IsLoading = true;
        StatusMessage = string.Empty;
        try
        {
            await using var db = new AppDbContext();
            var list = await db.Italok.OrderBy(i => i.Id).ToListAsync();
            Items = new ObservableCollection<Ital>(list);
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
        var result = _dialogs.ShowItalDialog();
        if (result == null) return;
        try
        {
            await using var db = new AppDbContext();
            db.Italok.Add(result);
            await db.SaveChangesAsync();
            Items.Add(result);
            SelectedItem  = result;
            StatusMessage = "Ital sikeresen hozzáadva.";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Mentési hiba: {ex.Message}", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async Task EditAsync()
    {
        if (SelectedItem == null) return;
        var result = _dialogs.ShowItalDialog(SelectedItem);
        if (result == null) return;
        try
        {
            await using var db = new AppDbContext();
            db.Italok.Update(result);
            await db.SaveChangesAsync();

            var idx = Items.IndexOf(SelectedItem);
            Items.RemoveAt(idx);
            Items.Insert(idx, result);
            SelectedItem  = result;
            StatusMessage = "Ital sikeresen frissítve.";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Mentési hiba: {ex.Message}", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async Task DeleteAsync()
    {
        if (SelectedItem == null) return;
        if (!_dialogs.ConfirmDelete(SelectedItem.Nev)) return;
        try
        {
            await using var db = new AppDbContext();
            db.Italok.Remove(SelectedItem);
            await db.SaveChangesAsync();
            Items.Remove(SelectedItem);
            SelectedItem  = null;
            StatusMessage = "Ital törölve.";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Törlési hiba: {ex.Message}", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}

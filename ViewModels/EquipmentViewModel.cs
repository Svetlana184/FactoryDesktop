using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FactoryDesktop.Models;
using FactoryDesktop.Services;
using FactoryDesktop.Views;

namespace FactoryDesktop.ViewModels;

public partial class EquipmentViewModel : ViewModelBase
{
    private readonly ApiClient _api;
    private readonly EquipmentService _service;
    private List<Equipment> _all = new();

    public ApiClient GetApi() => _api;
    public Window? Owner { get; set; }

    [ObservableProperty] private Equipment? selectedEquipment;
    [ObservableProperty] private string search = "";
    [ObservableProperty] private string statusFilter = "все";
    [ObservableProperty] private int page = 1;
    [ObservableProperty] private int pageSize = 25;
    [ObservableProperty] private string error = "";

    public List<Equipment> PageItems { get; private set; } = new();
    public int TotalFiltered { get; private set; }
    public int TotalPages => Math.Max(1, (int)Math.Ceiling(TotalFiltered / (double)PageSize));
    public bool CanPrev => Page > 1;
    public bool CanNext => Page < TotalPages;

    public EquipmentViewModel(ApiClient api)
    {
        _api = api;
        _service = new EquipmentService(api);
    }

    public override Task LoadAsync() => RefreshAsync();

    [RelayCommand]
    private async Task RefreshAsync()
    {
        _all = (await _service.GetAllAsync() ?? new())
            .Where(e => Session.Current.WorkshopId == null || e.WorkshopId == Session.Current.WorkshopId)
            .ToList();
        ApplyFilter();
    }

    private void ApplyFilter()
    {
        var q = _all.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(Search))
            q = q.Where(e => e.Name.Contains(Search, StringComparison.OrdinalIgnoreCase)
                          || e.EquipmentNumber.Contains(Search, StringComparison.OrdinalIgnoreCase));
        if (StatusFilter != "все")
            q = q.Where(e => e.Status == StatusFilter);

        var filtered = q.OrderBy(e => e.EquipmentNumber).ToList();
        TotalFiltered = filtered.Count;
        PageItems = filtered.Skip((Page - 1) * PageSize).Take(PageSize).ToList();

        OnPropertyChanged(nameof(PageItems));
        OnPropertyChanged(nameof(TotalFiltered));
        OnPropertyChanged(nameof(TotalPages));
        OnPropertyChanged(nameof(CanPrev));
        OnPropertyChanged(nameof(CanNext));
    }

    [RelayCommand] private void NextPage() { if (CanNext) { Page++; ApplyFilter(); } }
    [RelayCommand] private void PrevPage() { if (CanPrev) { Page--; ApplyFilter(); } }

    [RelayCommand]
    private void ResetFilters() { Search = ""; StatusFilter = "все"; Page = 1; ApplyFilter(); }

    partial void OnSearchChanged(string value) { Page = 1; ApplyFilter(); }
    partial void OnStatusFilterChanged(string value) { Page = 1; ApplyFilter(); }
    partial void OnPageSizeChanged(int value) { Page = 1; ApplyFilter(); }

    [RelayCommand]
    private async Task AddAsync()
    {
        if (Owner is null) return;
        var dlg = new EquipmentFormWindow(_api, null);
        await dlg.ShowDialog(Owner);
    }

    [RelayCommand]
    private async Task EditAsync(Equipment? eq)
    {
        if (Owner is null || eq is null) return;
        var dlg = new EquipmentFormWindow(_api, eq);
        await dlg.ShowDialog(Owner);
    }

    [RelayCommand]
    private async Task HistoryAsync(Equipment? eq)
    {
        if (Owner is null || eq is null) return;
        var dlg = new EquipmentCardWindow(_api, eq, true);
        await dlg.ShowDialog(Owner);
    }

    [RelayCommand]
    private async Task OpenCardAsync(Equipment? eq)
    {
        if (Owner is null || eq is null) return;
        var dlg = new EquipmentCardWindow(_api, eq, false);
        await dlg.ShowDialog(Owner);
    }

    [RelayCommand]
    private async Task DeleteAsync(Equipment eq)
    {
        var res = await _service.DeleteAsync(eq.EquipmentNumber);
        if (!res.IsSuccessStatusCode)
        {
            Error = res.StatusCode == System.Net.HttpStatusCode.Conflict
                ? "Оборудование нельзя удалить, так как у него есть связанные заявки"
                : $"Ошибка удаления: {(int)res.StatusCode}";
        }
    }
}
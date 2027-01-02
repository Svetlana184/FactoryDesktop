using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FactoryDesktop.Models;
using FactoryDesktop.Services;
using MsBox.Avalonia;

namespace FactoryDesktop.ViewModels;

public partial class EquipmentFormViewModel : ViewModelBase
{
    private readonly EquipmentService _service;
    private Window currentWindow;
    private readonly bool _isEdit;

    public string Title => _isEdit ? "Редактирование оборудования" : "Добавление оборудования";

    [ObservableProperty] private Equipment equipment = new();
    [ObservableProperty] private DateTimeOffset? commissionDate;
    [ObservableProperty] private DateTimeOffset? workDate;
    [ObservableProperty] private DateTimeOffset? garantiaDate;
    [ObservableProperty] private bool isEditMode;

    public EquipmentFormViewModel(ApiClient api, Window _currentWindow, Equipment? existing = null)
    {
        _service = new EquipmentService(api);
        currentWindow = _currentWindow;
        _isEdit = existing is not null;
        IsEditMode = _isEdit;

        if (existing is not null)
        {
            Equipment = existing;
            CommissionDate = existing.CommissionDate is null ? null : new DateTimeOffset(existing.CommissionDate.Value.ToDateTime(TimeOnly.MinValue));
            WorkDate = existing.WorkDate is null ? null : new DateTimeOffset(existing.WorkDate.Value.ToDateTime(TimeOnly.MinValue));
            GarantiaDate = existing.GarantiaDate is null ? null : new DateTimeOffset(existing.GarantiaDate.Value.ToDateTime(TimeOnly.MinValue));
        }
        else
        {
            Equipment = new Equipment { Status = "в работе", WorkshopId = Session.Current.WorkshopId };
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Equipment.EquipmentNumber) || string.IsNullOrWhiteSpace(Equipment.Name))
        {
            await MessageBoxManager.GetMessageBoxStandard(
                "Ошибка", "Заполните инвентарный номер и наименование").ShowAsync();
            return;
        }
        if (CommissionDate is not null && WorkDate is not null && WorkDate < CommissionDate)
        {
            await MessageBoxManager.GetMessageBoxStandard(
                "Ошибка", "Дата ввода в работу не может быть раньше даты ввода в эксплуатацию").ShowAsync();
            return;
        }

        Equipment.CommissionDate = CommissionDate is null ? null : DateOnly.FromDateTime(CommissionDate.Value.DateTime);
        Equipment.WorkDate = WorkDate is null ? null : DateOnly.FromDateTime(WorkDate.Value.DateTime);
        Equipment.GarantiaDate = GarantiaDate is null ? null : DateOnly.FromDateTime(GarantiaDate.Value.DateTime);
        Equipment.WorkshopId = Session.Current.WorkshopId;

        var res = _isEdit
            ? await _service.UpdateAsync(Equipment.EquipmentNumber, Equipment)
            : await _service.CreateAsync(Equipment);

        if (!res.IsSuccessStatusCode)
        {
            await MessageBoxManager.GetMessageBoxStandard(
                "Ошибка", "Ошибка сохранения").ShowAsync();
            return;
        }

        currentWindow.Close();
    }
}
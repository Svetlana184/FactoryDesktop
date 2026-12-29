using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FactoryDesktop.Models;
using FactoryDesktop.Services;

namespace FactoryDesktop.ViewModels;

public partial class EquipmentFormViewModel : ViewModelBase
{
    private readonly EquipmentService _service;
    private readonly bool _isEdit;

    public string Title => _isEdit ? "Редактирование оборудования" : "Добавление оборудования";

    [ObservableProperty] private string equipmentNumber = "";
    [ObservableProperty] private string name = "";
    [ObservableProperty] private string model = "";
    [ObservableProperty] private string zavodNumber = "";
    [ObservableProperty] private DateTimeOffset? commissionDate;
    [ObservableProperty] private DateTimeOffset? workDate;
    [ObservableProperty] private string manufacturer = "";
    [ObservableProperty] private DateTimeOffset? garantiaDate;
    [ObservableProperty] private string status = "в работе";
    [ObservableProperty] private string passportLink = "";
    [ObservableProperty] private string error = "";
    [ObservableProperty] private bool isBusy;
    [ObservableProperty] private bool isEditMode;

    

    public event Action? Saved;

    public EquipmentFormViewModel(ApiClient api, Equipment? existing = null)
    {
        _service = new EquipmentService(api);
        _isEdit = existing is not null;
        IsEditMode = _isEdit;

        if (existing is not null)
        {
            EquipmentNumber = existing.EquipmentNumber;
            Name = existing.Name;
            Model = existing.Model;
            ZavodNumber = existing.ZavodNumber;
            CommissionDate = existing.CommissionDate is null ? null : new DateTimeOffset(existing.CommissionDate.Value.ToDateTime(TimeOnly.MinValue));
            WorkDate = existing.WorkDate is null ? null : new DateTimeOffset(existing.WorkDate.Value.ToDateTime(TimeOnly.MinValue));
            Manufacturer = existing.Manufacturer;
            GarantiaDate = existing.GarantiaDate is null ? null : new DateTimeOffset(existing.GarantiaDate.Value.ToDateTime(TimeOnly.MinValue));
            Status = existing.Status ?? "в работе";
            PassportLink = existing.PassportLink ?? "";
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(EquipmentNumber) || string.IsNullOrWhiteSpace(Name))
        {
            Error = "Заполните обязательные поля: инвентарный номер и наименование";
            return;
        }

        if (CommissionDate is not null && WorkDate is not null && WorkDate < CommissionDate)
        {
            Error = "Дата ввода в работу не может быть раньше даты ввода в эксплуатацию";
            return;
        }

        IsBusy = true;
        Error = "";

        var dto = new Equipment{
            EquipmentNumber = EquipmentNumber,
            Name = Name,
            Model = Model,
            ZavodNumber = ZavodNumber,
            CommissionDate = CommissionDate?.Date is null ? null : DateOnly.FromDateTime(CommissionDate.Value.DateTime),
            WorkDate = WorkDate?.Date is null ? null : DateOnly.FromDateTime(WorkDate.Value.DateTime),
            WorkshopId = Session.Current.WorkshopId,
            Status = Status,
            PassportLink = PassportLink,
            Manufacturer = Manufacturer,
            GarantiaDate = GarantiaDate?.Date is null ? null : DateOnly.FromDateTime(GarantiaDate.Value.DateTime)
        };

        var res = _isEdit
            ? await _service.UpdateAsync(EquipmentNumber, dto)
            : await _service.CreateAsync(dto);

        IsBusy = false;

        if (!res.IsSuccessStatusCode)
        {
            Error = res.StatusCode == System.Net.HttpStatusCode.Conflict
                ? "Оборудование с таким инвентарным номером уже существует"
                : $"Ошибка сохранения: {(int)res.StatusCode}";
            return;
        }

        Saved?.Invoke();
    }
}
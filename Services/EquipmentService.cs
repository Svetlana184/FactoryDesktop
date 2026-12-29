using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using FactoryDesktop.Models;

namespace FactoryDesktop.Services;

public class EquipmentService
{
    private readonly ApiClient _api;
    public EquipmentService(ApiClient api) => _api = api;

    public Task<List<Equipment>?> GetAllAsync() =>
        _api.GetAsync<List<Equipment>>("api/equipment");

    public Task<Equipment?> GetByIdAsync(string id) =>
        _api.GetAsync<Equipment>($"api/equipment/{id}");

    public Task<List<WorkOrder>?> GetOrdersAsync(string id) =>
        _api.GetAsync<List<WorkOrder>>($"api/equipment/{id}/orders");

    public Task<List<Schedule>?> GetScheduleAsync(string id) =>
        _api.GetAsync<List<Schedule>>($"api/equipment/{id}/schedule");

    public Task<HttpResponseMessage> CreateAsync(Equipment dto) =>
        _api.PostAsync("api/equipment", dto);

    public Task<HttpResponseMessage> UpdateAsync(string id, Equipment dto) =>
        _api.PutAsync($"api/equipment/{id}", dto);

    public Task<HttpResponseMessage> DeleteAsync(string id) =>
        _api.DeleteAsync($"api/equipment/{id}");
}
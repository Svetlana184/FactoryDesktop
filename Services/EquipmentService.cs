using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using FactoryDesktop.Models;
using System;
using System.Net.Http.Json;

namespace FactoryDesktop.Services;

public class EquipmentService
{
    private readonly HttpClient _http = new() { BaseAddress = new Uri("http://localhost:5010/") };

    public Task<List<Equipment>?> GetAllAsync() =>
        _http.GetFromJsonAsync<List<Equipment>>("api/equipment")!;

    public Task<List<WorkOrder>?> GetOrdersAsync(string id) =>
        _http.GetFromJsonAsync<List<WorkOrder>>($"api/equipment/{id}/orders");

    public Task<List<Schedule>?> GetScheduleAsync(string id) =>
        _http.GetFromJsonAsync<List<Schedule>>($"api/equipment/{id}/schedule");

    public Task<HttpResponseMessage> CreateAsync(Equipment eq) =>
        _http.PostAsJsonAsync("api/equipment", eq);

    public Task<HttpResponseMessage> UpdateAsync(string id, Equipment eq) =>
        _http.PutAsJsonAsync($"api/equipment/{id}", eq);

    public Task<HttpResponseMessage> DeleteAsync(string id) =>
        _http.DeleteAsync($"api/equipment/{id}");
}
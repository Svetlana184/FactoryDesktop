using System.Collections.Generic;
using System.Threading.Tasks;
using FactoryDesktop.Models;

namespace FactoryDesktop.Services;

public class WorkOrderService
{
    private readonly ApiClient _api;
    public WorkOrderService(ApiClient api) => _api = api;

    public Task<List<WorkOrder>?> GetAllAsync() =>
        _api.GetAsync<List<WorkOrder>>("workorder");

    public Task<WorkOrder?> GetByIdAsync(int id) =>
        _api.GetAsync<WorkOrder>($"workorder/{id}");
}
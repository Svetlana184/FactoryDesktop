using System.Collections.Generic;
using System.Threading.Tasks;
using FactoryDesktop.Models;

namespace FactoryDesktop.Services;

public class ScheduleService
{
    private readonly ApiClient _api;
    public ScheduleService(ApiClient api) => _api = api;

    public Task<List<Schedule>?> GetAllAsync() =>
        _api.GetAsync<List<Schedule>>("schedule");

    public Task<Schedule?> GetByIdAsync(int id) =>
        _api.GetAsync<Schedule>($"schedule/{id}");
}
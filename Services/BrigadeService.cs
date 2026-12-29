using System.Collections.Generic;
using System.Threading.Tasks;
using FactoryDesktop.Models;

namespace FactoryDesktop.Services;

public class BrigadeService
{
    private readonly ApiClient _api;
    public BrigadeService(ApiClient api) => _api = api;

    public Task<List<Brigade>?> GetAllAsync() =>
        _api.GetAsync<List<Brigade>>("brigade");

    public Task<Brigade?> GetByIdAsync(int id) =>
        _api.GetAsync<Brigade>($"brigade/{id}");
}
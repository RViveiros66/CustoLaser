using CustoLaser.Domain.Models;

namespace CustoLaser.Domain.Interfaces.Repositories;

public interface ISystemParameterRepository
{
    Task AddAsync(ParameterSystem entity);
    Task UpdateAsync(ParameterSystem entity);
    Task DeleteAsync(int id);

    Task<ParameterSystem?> GetByIdAsync(int id);
    Task<List<ParameterSystem>> GetAllAsync();

    Task<ParameterSystem?> GetByKeyAsync(string key);
    Task<ParameterSystem?> GetActiveByKeyAsync(string key);
}



using CustoLaser.Domain.Models;

namespace CustoLaser.Domain.Interfaces.Repositories;

public interface IParametroSistemaRepository
{
    Task AddAsync(ParametroSistema entity);
    Task UpdateAsync(ParametroSistema entity);
    Task DeleteAsync(int id);

    Task<ParametroSistema?> GetByIdAsync(int id);
    Task<List<ParametroSistema>> GetAllAsync();

    Task<ParametroSistema?> GetByKeyAsync(string key);
    Task<ParametroSistema?> GetActiveByKeyAsync(string key);
}



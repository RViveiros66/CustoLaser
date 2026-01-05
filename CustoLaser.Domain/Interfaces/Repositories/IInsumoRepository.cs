using CustoLaser.Domain.Models;

namespace CustoLaser.Domain.Interfaces.Repositories
{
    public interface IInsumoRepository : IRepository<Insumo>
    {
        Task<bool> NomeJaExisteAsync(string nome);
    }
}

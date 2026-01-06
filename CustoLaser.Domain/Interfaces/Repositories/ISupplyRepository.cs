using CustoLaser.Domain.Models;

namespace CustoLaser.Domain.Interfaces.Repositories
{
    public interface ISupplyRepository : IRepository<Insumo>
    {
        Task<bool> NomeJaExisteAsync(string nome);
    }
}

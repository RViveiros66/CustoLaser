using CustoLaser.Domain.Models;

namespace CustoLaser.Domain.Interfaces.Repositories
{
    public interface ISupplyRepository : IRepository<Supply>
    {
        Task<bool> NomeJaExisteAsync(string nome);
    }
}

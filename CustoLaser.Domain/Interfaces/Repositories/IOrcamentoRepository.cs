using System.Collections.Generic;
using System.Threading.Tasks;
using CustoLaser.Domain.Entities;

namespace CustoLaser.Domain.Interfaces.Repositories
{
    public interface IOrcamentoRepository
    {
        Task AddAsync(Orcamento orcamento);

        Task<Orcamento?> GetByIdAsync(int id);

        Task<IEnumerable<Orcamento>> GetAllAsync();
    }
}

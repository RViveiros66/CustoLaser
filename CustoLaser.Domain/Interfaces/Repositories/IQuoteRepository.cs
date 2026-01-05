using System.Collections.Generic;
using System.Threading.Tasks;
using CustoLaser.Domain.Entities;

namespace CustoLaser.Domain.Interfaces.Repositories
{
    public interface IQuoteRepository
    {
        Task AddAsync(Quote orcamento);

        Task<Quote?> GetByIdAsync(int id);

        Task<IEnumerable<Quote>> GetAllAsync();
    }
}

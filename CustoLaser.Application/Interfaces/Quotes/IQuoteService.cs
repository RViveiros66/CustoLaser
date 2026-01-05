using CustoLaser.Domain.Entities;

namespace CustoLaser.Application.Interfaces.Quotes

{
    public interface IQuoteService
    {
        Task<int> CreateAsync(Quote quote);
        Task<Quote?> GetByIdAsync(int id);
        Task<IEnumerable<Quote>> GetAllAsync();
    }
}



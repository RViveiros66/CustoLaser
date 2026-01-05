using CustoLaser.Application.Interfaces.Quotes;
using CustoLaser.Domain.Entities;
using CustoLaser.Domain.Interfaces.Repositories;

namespace CustoLaser.Application.Services.Quotes
{
    public class QuoteService : IQuoteService
    {
        private readonly IQuoteRepository _quoteRepository;

        public QuoteService(IQuoteRepository quoteRepository)
        {
            _quoteRepository = quoteRepository;
        }

        public async Task<int> CreateAsync(Quote quote)
        {
            await _quoteRepository.AddAsync(quote);
            return quote.Id;
        }

        public async Task<Quote?> GetByIdAsync(int id)
        {
            return await _quoteRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Quote>> GetAllAsync()
        {
            return await _quoteRepository.GetAllAsync();
        }
    }
}


using CustoLaser.Domain.Entities;
using CustoLaser.Domain.Interfaces.Repositories;
using CustoLaser.Infra.Context;
using Microsoft.EntityFrameworkCore;

namespace CustoLaser.Infra.Repositories.Quotes
{
    public class QuoteRepository : IQuoteRepository
    {
        private readonly AppDbContext _context;

        public QuoteRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Quote quote)
        {
            _context.Set<Quote>().Add(quote);
            await _context.SaveChangesAsync();
        }

        public async Task<Quote?> GetByIdAsync(int id)
        {
            return await _context.Set<Quote>()
                .Include(o => o.Itens)
                    .ThenInclude(i => i.Produto)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<IEnumerable<Quote>> GetAllAsync()
        {
            return await _context.Set<Quote>()
                .Include(o => o.Itens)
                    .ThenInclude(i => i.Produto)
                .OrderByDescending(o => o.DataCriacao)
                .ToListAsync();
        }

    }
}

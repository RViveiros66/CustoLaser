using CustoLaser.Domain.Entities;
using CustoLaser.Domain.Interfaces.Repositories;
using CustoLaser.Infra.Context;
using Microsoft.EntityFrameworkCore;

namespace CustoLaser.Infra.Repositories.Orcamentos
{
    public class OrcamentoRepository : IOrcamentoRepository
    {
        private readonly AppDbContext _context;

        public OrcamentoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Orcamento orcamento)
        {
            _context.Set<Orcamento>().Add(orcamento);
            await _context.SaveChangesAsync();
        }

        public async Task<Orcamento?> GetByIdAsync(int id)
        {
            return await _context.Set<Orcamento>()
                .Include(o => o.Itens)
                    .ThenInclude(i => i.Produto)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<IEnumerable<Orcamento>> GetAllAsync()
        {
            return await _context.Set<Orcamento>()
                .Include(o => o.Itens)
                    .ThenInclude(i => i.Produto)
                .OrderByDescending(o => o.DataCriacao)
                .ToListAsync();
        }

    }
}

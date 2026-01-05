using CustoLaser.Domain.Interfaces.Repositories;
using CustoLaser.Infra.Context;
using Microsoft.EntityFrameworkCore;

namespace CustoLaser.Infra.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly AppDbContext _context;

        public ProdutoRepository(AppDbContext context)
        {
            _context = context;
        }

        // =======================
        // IRepository<Produto>
        // =======================

        public async Task<Produto> AddAsync(Produto entity)
        {
            await _context.Produtos.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<Produto> UpdateAsync(Produto entity)
        {
            _context.Produtos.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.Produtos.FindAsync(id);
            if (entity == null)
                return false;

            _context.Produtos.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Produto?> GetByIdAsync(int id)
        {
            return await _context.Produtos
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<Produto>> GetAllAsync()
        {
            return await _context.Produtos
                .OrderBy(p => p.Nome)
                .ToListAsync();
        }

        // =======================
        // IProdutoRepository
        // =======================

        public async Task<List<Produto>> GetAtivosAsync()
        {
            return await _context.Produtos
                .Include(p => p.Insumos)
                    .ThenInclude(pi => pi.Insumo)
                .OrderBy(p => p.Nome)
                .ToListAsync();
        }

        public async Task<Produto?> GetByIdWithInsumosAsync(int id)
        {
            return await _context.Produtos
                .Include(p => p.Insumos)
                    .ThenInclude(pi => pi.Insumo)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Produto?> GetByNomeAsync(string nome)
        {
            return await _context.Produtos
                .FirstOrDefaultAsync(p =>
                    p.Nome.ToLower() == nome.ToLower());
        }
    }
}
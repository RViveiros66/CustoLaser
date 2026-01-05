using CustoLaser.Domain.Interfaces.Repositories;
using CustoLaser.Domain.Models;
using CustoLaser.Infra.Context;
using Microsoft.EntityFrameworkCore;

namespace CustoLaser.Infra.Repositories
{
    public class ProdutoInsumoRepository : IProdutoInsumoRepository
    {
        private readonly AppDbContext _context;

        public ProdutoInsumoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ProdutoInsumo?> GetByIdAsync(int id)
        {
            return await _context.ProdutoInsumos
                .Include(pi => pi.Insumo)
                .FirstOrDefaultAsync(pi => pi.Id == id);
        }

        public async Task<List<ProdutoInsumo>> GetByProdutoAsync(int produtoId)
        {
            return await _context.ProdutoInsumos
                .Include(pi => pi.Insumo)
                .Where(pi => pi.ProdutoId == produtoId)
                .ToListAsync();
        }

        public async Task<decimal> GetCustoTotalPorProdutoAsync(int produtoId)
        {
            return await _context.ProdutoInsumos
                .Where(pi => pi.ProdutoId == produtoId)
                .SumAsync(pi => pi.CustoTotalSnapshot);
        }

        public async Task AddAsync(ProdutoInsumo produtoInsumo)
        {
            await _context.ProdutoInsumos.AddAsync(produtoInsumo);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(ProdutoInsumo produtoInsumo)
        {
            _context.ProdutoInsumos.Update(produtoInsumo);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(ProdutoInsumo produtoInsumo)
        {
            _context.ProdutoInsumos.Remove(produtoInsumo);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarSnapshotsPorInsumoAsync(int insumoId, decimal novoCusto)
        {
            var itens = await _context.ProdutoInsumos
                .Where(pi => pi.InsumoId == insumoId)
                .ToListAsync();

            foreach (var item in itens)
            {
                item.AtualizarCustoSnapshot(novoCusto);
            }

            await _context.SaveChangesAsync();
        }
    }
}




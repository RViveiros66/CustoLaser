using CustoLaser.Domain.Interfaces.Repositories;
using CustoLaser.Domain.Models;
using CustoLaser.Infra.Context;
using Microsoft.EntityFrameworkCore;

namespace CustoLaser.Infra.Repositories
{
    public class ProductSupplyRepository : IProductSupplyRepository
    {
        private readonly AppDbContext _context;

        public ProductSupplyRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ProductSupply?> GetByIdAsync(int id)
        {
            return await _context.ProdutoInsumos
                .Include(pi => pi.Insumo)
                .FirstOrDefaultAsync(pi => pi.Id == id);
        }

        public async Task<List<ProductSupply>> GetByProductAsync(int produtoId)
        {
            return await _context.ProdutoInsumos
                .Include(pi => pi.Insumo)
                .Where(pi => pi.ProductId == produtoId)
                .ToListAsync();
        }

        public async Task<decimal> GetCustoTotalPorProdutoAsync(int produtoId)
        {
            return await _context.ProdutoInsumos
                .Where(pi => pi.ProductId == produtoId)
                .SumAsync(pi => pi.CustoTotalSnapshot);
        }

        public async Task AddAsync(ProductSupply produtoInsumo)
        {
            await _context.ProdutoInsumos.AddAsync(produtoInsumo);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(ProductSupply produtoInsumo)
        {
            _context.ProdutoInsumos.Update(produtoInsumo);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(ProductSupply produtoInsumo)
        {
            _context.ProdutoInsumos.Remove(produtoInsumo);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarSnapshotsPorInsumoAsync(int insumoId, decimal novoCusto)
        {
            var itens = await _context.ProdutoInsumos
                .Where(pi => pi.SupplyId == insumoId)
                .ToListAsync();

            foreach (var item in itens)
            {
                item.AtualizarCustoSnapshot(novoCusto);
            }

            await _context.SaveChangesAsync();
        }
    }
}




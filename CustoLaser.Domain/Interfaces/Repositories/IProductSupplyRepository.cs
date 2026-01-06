using CustoLaser.Domain.Models;

namespace CustoLaser.Domain.Interfaces.Repositories
{
    public interface IProductSupplyRepository
    {
        Task<ProductSupply?> GetByIdAsync(int id);

        Task<List<ProductSupply>> GetByProductAsync(int produtoId);

        Task<decimal> GetCustoTotalPorProdutoAsync(int produtoId);

        Task AddAsync(ProductSupply produtoInsumo);

        Task UpdateAsync(ProductSupply produtoInsumo);

        Task DeleteAsync(ProductSupply produtoInsumo);

        Task AtualizarSnapshotsPorInsumoAsync(int insumoId, decimal novoCusto);
    }
}

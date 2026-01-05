using CustoLaser.Domain.Models;

namespace CustoLaser.Domain.Interfaces.Repositories
{
    public interface IProdutoInsumoRepository
    {
        Task<ProdutoInsumo?> GetByIdAsync(int id);

        Task<List<ProdutoInsumo>> GetByProdutoAsync(int produtoId);

        Task<decimal> GetCustoTotalPorProdutoAsync(int produtoId);

        Task AddAsync(ProdutoInsumo produtoInsumo);

        Task UpdateAsync(ProdutoInsumo produtoInsumo);

        Task DeleteAsync(ProdutoInsumo produtoInsumo);

        Task AtualizarSnapshotsPorInsumoAsync(int insumoId, decimal novoCusto);
    }
}

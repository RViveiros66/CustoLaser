using CustoLaser.Application.DTOs.ProdutoInsumos;

namespace CustoLaser.Application.Interfaces;

public interface IProdutoInsumoService
{
    // =======================
    // Queries
    // =======================

    Task<IEnumerable<ProdutoInsumoDto>> GetByProdutoAsync(int produtoId);
    Task<ProdutoInsumoDto?> GetByIdAsync(int id);

    // =======================
    // Commands
    // =======================

    Task<ProdutoInsumoDto> CreateAsync(CreateProdutoInsumoDto dto);
    Task<ProdutoInsumoDto?> UpdateAsync(UpdateProdutoInsumoDto dto);
    Task<bool> DeleteAsync(int id);

    // =======================
    // Business rules
    // =======================

    Task<decimal> CalculateTotalCostAsync(int produtoId);
}


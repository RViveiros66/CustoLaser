using CustoLaser.Application.DTOs.ProductSupplies;

namespace CustoLaser.Application.Interfaces;

public interface IProductSupplyService
{
    // =======================
    // Queries
    // =======================

    Task<IEnumerable<ProductSupplyDto>> GetByProductAsync(int produtoId);
    Task<ProductSupplyDto?> GetByIdAsync(int id);

    // =======================
    // Commands
    // =======================

    Task<ProductSupplyDto> CreateAsync(CreateProductSupplyDto dto);
    Task<ProductSupplyDto?> UpdateAsync(UpdateProductSupplyDto dto);
    Task<bool> DeleteAsync(int id);

    // =======================
    // Business rules
    // =======================

    Task<decimal> CalculateTotalCostAsync(int produtoId);
}


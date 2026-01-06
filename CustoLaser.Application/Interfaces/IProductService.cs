using CustoLaser.Application.DTOs.Products;

public interface IProductService
{
    Task<List<ProductDto>> GetAllAsync();
    Task<ProductDto?> GetByIdAsync(int id);
    Task<ProductDto?> GetByNameAsync(string name);

    Task CreateAsync(CreateProductDto dto);
    Task UpdateAsync(int id, UpdateProductDto dto);
    Task DeleteAsync(int id);

    Task<decimal> CalculateTotalCostAsync(int produtoId);
}

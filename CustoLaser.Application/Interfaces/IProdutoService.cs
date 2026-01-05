using CustoLaser.Application.DTOs.Produtos;

public interface IProdutoService
{
    Task<List<ProdutoDto>> GetAllAsync();
    Task<ProdutoDto?> GetByIdAsync(int id);
    Task<ProdutoDto?> GetByNameAsync(string name);

    Task CreateAsync(CreateProdutoDto dto);
    Task UpdateAsync(int id, UpdateProdutoDto dto);
    Task DeleteAsync(int id);

    Task<decimal> CalculateTotalCostAsync(int produtoId);
}

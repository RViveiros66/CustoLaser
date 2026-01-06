namespace CustoLaser.Domain.Interfaces.Repositories
{
    public interface IProductRepository : IRepository<Product>
    {
        Task<List<Product>> GetActivsAsync();
        Task<Product?> GetByIdWithSuppliesAsync(int id);
        Task<Product?> GetByNameAsync(string nome);
    }
}
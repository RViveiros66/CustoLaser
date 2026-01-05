namespace CustoLaser.Domain.Interfaces.Repositories
{
    public interface IProdutoRepository : IRepository<Produto>
    {
        Task<List<Produto>> GetAtivosAsync();
        Task<Produto?> GetByIdWithInsumosAsync(int id);
        Task<Produto?> GetByNomeAsync(string nome);
    }
}
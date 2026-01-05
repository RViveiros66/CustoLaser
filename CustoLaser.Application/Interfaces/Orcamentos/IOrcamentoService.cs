using CustoLaser.Domain.Entities;

namespace CustoLaser.Application.Interfaces.Orcamentos
{
    public interface IOrcamentoService
    {
        Task<int> CriarAsync(Orcamento orcamento);
        Task<Orcamento?> ObterPorIdAsync(int id);
        Task<IEnumerable<Orcamento>> ObterTodosAsync();
    }
}


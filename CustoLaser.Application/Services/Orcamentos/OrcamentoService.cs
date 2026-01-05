using CustoLaser.Application.Interfaces.Orcamentos;
using CustoLaser.Domain.Entities;
using CustoLaser.Domain.Interfaces.Repositories;

namespace CustoLaser.Application.Services.Orcamentos
{
    public class OrcamentoService : IOrcamentoService
    {
        private readonly IOrcamentoRepository _orcamentoRepository;

        public OrcamentoService(IOrcamentoRepository orcamentoRepository)
        {
            _orcamentoRepository = orcamentoRepository;
        }

        public async Task<int> CriarAsync(Orcamento orcamento)
        {
            await _orcamentoRepository.AddAsync(orcamento);
            return orcamento.Id;
        }

        public async Task<Orcamento?> ObterPorIdAsync(int id)
        {
            return await _orcamentoRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Orcamento>> ObterTodosAsync()
        {
            return await _orcamentoRepository.GetAllAsync();
        }
    }
}


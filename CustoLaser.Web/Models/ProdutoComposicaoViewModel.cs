using CustoLaser.Application.DTOs.ProdutoInsumos;

namespace CustoLaser.Web.Models
{
    public class ProdutoComposicaoViewModel
    {
        public int ProdutoId { get; set; }
        public string ProdutoNome { get; set; } = string.Empty;

        public IEnumerable<ProdutoInsumoDto> Itens { get; set; } = Enumerable.Empty<ProdutoInsumoDto>();
        public decimal CustoTotal { get; set; }

        // ✅ agora é "rico": Id, Nome, Unidade base
        public List<InsumoOpcaoViewModel> InsumosDisponiveis { get; set; } = new();

        public CreateProdutoInsumoDto NovoItem { get; set; } = new();
    }
}
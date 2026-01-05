using System.ComponentModel.DataAnnotations;

namespace CustoLaser.Web.Models.Orcamentos
{
    public class OrcamentoSimulacaoViewModel
    {
        [Range(0, 1000)]
        public decimal MargemPercentual { get; set; } = 30m;

        public List<OrcamentoItemInputViewModel> Itens { get; set; } = new();

        // Resultado
        public List<OrcamentoItemResultadoViewModel> Resultado { get; set; } = new();

        public decimal TotalCusto { get; set; }
        public decimal TotalPrecoSugerido { get; set; }
        public decimal TotalLucroEstimado { get; set; }
    }

    public class OrcamentoItemInputViewModel
    {
        public int ProdutoId { get; set; }
        public string Nome { get; set; } = string.Empty;

        [Range(0, 100000)]
        public decimal Quantidade { get; set; } = 0m; // pode ser 0 (não entra no orçamento)
    }

    public class OrcamentoItemResultadoViewModel
    {
        public int ProdutoId { get; set; }
        public string Nome { get; set; } = string.Empty;

        public decimal Quantidade { get; set; }

        public decimal CustoUnitario { get; set; }
        public decimal PrecoUnitario { get; set; }
        public decimal LucroUnitario { get; set; }

        public decimal CustoTotal { get; set; }
        public decimal PrecoTotal { get; set; }
        public decimal LucroTotal { get; set; }
    }
}


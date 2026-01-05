namespace CustoLaser.Web.Models.Orcamentos
{
    public class OrcamentoResultadoViewModel
    {
        public int? ProdutoId { get; set; }
        public string ProdutoNome { get; set; } = string.Empty;

        public decimal Quantidade { get; set; }
        public decimal MargemPercentual { get; set; }

        public decimal CustoUnitario { get; set; }
        public decimal PrecoUnitario { get; set; }
        public decimal LucroUnitario { get; set; }

        public decimal CustoTotal { get; set; }
        public decimal PrecoTotal { get; set; }
        public decimal LucroTotal { get; set; }
    }
}

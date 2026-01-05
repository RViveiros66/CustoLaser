namespace CustoLaser.Application.DTOs.Orcamentos
{
    public class CreateOrcamentoDto
    {
        // Produto existente (opcional)
        public int? ProdutoId { get; set; }

        // Produto novo (quando não houver ProdutoId)
        public string? ProdutoNome { get; set; }

        // Dados do orçamento
        public decimal Quantidade { get; set; }
        public decimal MargemPercentual { get; set; }

        // Valores calculados
        public decimal CustoUnitario { get; set; }
        public decimal PrecoUnitario { get; set; }
        public decimal LucroUnitario { get; set; }

        public decimal CustoTotal { get; set; }
        public decimal PrecoTotal { get; set; }
        public decimal LucroTotal { get; set; }
    }
}



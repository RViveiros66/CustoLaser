namespace CustoLaser.Application.DTOs.Orcamentos
{
    public class OrcamentoDto
    {
        public int Id { get; set; }

        // Produto (opcional — pode ser produto novo)
        public int? ProdutoId { get; set; }
        public string ProdutoNome { get; set; } = string.Empty;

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

        // Auditoria
        public DateTime DataCriacao { get; set; }
    }
}


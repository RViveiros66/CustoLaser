namespace CustoLaser.Application.DTOs.Produtos
{
    public class ProdutoPrecoCalculadoDto
    {
        public int ProdutoId { get; set; }
        public string Nome { get; set; } = string.Empty;

        public decimal CustoInsumos { get; set; }

        // NOVOS CAMPOS
        public decimal CustoTempo { get; set; }
        public decimal CustoTotal { get; set; }

        // Ex.: 30 significa 30%
        public decimal MargemPercentual { get; set; }

        public decimal PrecoSugerido { get; set; }

        public decimal LucroEstimado { get; set; }
    }

}


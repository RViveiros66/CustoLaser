namespace CustoLaser.Application.DTOs.ProdutoInsumos
{
    public class ProdutoInsumoDto
    {
        public int ProdutoInsumoId { get; set; }
        public int ProdutoId { get; set; }
        public int InsumoId { get; set; }
        public string InsumoNome { get; set; } = string.Empty;
        public decimal Quantidade { get; set; }
        public decimal CustoUnitarioSnapshot { get; set; }
        public string Unidade { get; set; } = string.Empty;
        public DateTime DataRegistro { get; set; }
    }
}

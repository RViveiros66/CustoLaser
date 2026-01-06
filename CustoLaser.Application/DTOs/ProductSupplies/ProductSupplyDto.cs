namespace CustoLaser.Application.DTOs.ProductSupplies
{
    public class ProductSupplyDto
    {
        public int ProductSupplyId { get; set; }
        public int ProductId { get; set; }
        public int SupplyId { get; set; }
        public string InsumoNome { get; set; } = string.Empty;
        public decimal Quantidade { get; set; }
        public decimal CustoUnitarioSnapshot { get; set; }
        public string Unidade { get; set; } = string.Empty;
        public DateTime DataRegistro { get; set; }
    }
}

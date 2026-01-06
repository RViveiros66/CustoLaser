using CustoLaser.Application.DTOs.ProductSupplies;

namespace CustoLaser.Application.DTOs.Products
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = string.Empty;

        public string Nome { get; set; } = string.Empty;
        public string? Description { get; set; }

        public int AlturaMm { get; set; }
        public int LarguraMm { get; set; }

        public decimal TempoCortePadraoMinutos { get; set; }

        public decimal? UltimoPrecoVenda { get; set; }
        public DateTime? DataUltimaVenda { get; set; }

        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public int MaquinaId { get; set; }
        public string? MaquinaNome { get; set; }

        public string CategoriaNome { get; set; } = string.Empty;

        public List<ProductSupplyDto> Insumos { get; set; } = new();
    }
}

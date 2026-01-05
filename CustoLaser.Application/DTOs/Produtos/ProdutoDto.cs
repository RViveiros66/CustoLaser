using CustoLaser.Application.DTOs.ProdutoInsumos;

namespace CustoLaser.Application.DTOs.Produtos
{
    public class ProdutoDto
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = string.Empty;

        public string Nome { get; set; } = string.Empty;
        public string? Descricao { get; set; }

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

        public List<ProdutoInsumoDto> Insumos { get; set; } = new();
    }
}

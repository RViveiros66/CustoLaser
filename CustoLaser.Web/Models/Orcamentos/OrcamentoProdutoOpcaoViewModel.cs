namespace CustoLaser.Web.Models.Orcamentos
{
    public class OrcamentoProdutoOpcaoViewModel
    {
        public int ProdutoId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Codigo { get; set; } = string.Empty;  // Código do produto
        public string Categoria { get; set; } = string.Empty;  // Categoria do produto
        public string Tamanho { get; set; } = string.Empty;  // Tamanho do produto
        public decimal UltimoValorVenda { get; set; }  // Adicionado
        public DateTime? UltimaVenda { get; set; }  // Adicionado
    }
}
using CustoLaser.Application.DTOs.Produtos;

namespace CustoLaser.Web.Models.Produtos
{
    public class ProdutosPrecoListaViewModel
    {
        public decimal MargemPercentual { get; set; }
        public List<ProdutoPrecoCalculadoDto> Itens { get; set; } = new();
    }
}
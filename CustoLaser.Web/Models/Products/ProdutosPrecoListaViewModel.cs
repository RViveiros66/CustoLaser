using CustoLaser.Application.DTOs.Products;

namespace CustoLaser.Web.Models.Produtos
{
    public class ProdutosPrecoListaViewModel
    {
        public decimal MargemPercentual { get; set; }
        public List<CalculatedProductPriceDto> Itens { get; set; } = new();
    }
}
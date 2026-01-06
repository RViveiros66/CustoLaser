using CustoLaser.Application.DTOs.ProductSupplies;

namespace CustoLaser.Web.Models
{
    public class ProductCompositionViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;

        public IEnumerable<ProductSupplyDto> Items { get; set; } = Enumerable.Empty<ProductSupplyDto>();
        public decimal TotalCost { get; set; }

        // Dropdown options for supplies (rich: Id, Name, Base Unit)
        public List<SupplyOptionViewModel> AvailableSupplies { get; set; } = new();

        public CreateProductSupplyDto NewItem { get; set; } = new();
    }
}

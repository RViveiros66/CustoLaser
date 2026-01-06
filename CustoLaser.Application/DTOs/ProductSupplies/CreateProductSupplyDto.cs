using CustoLaser.Domain.Enums;

namespace CustoLaser.Application.DTOs.ProductSupplies
{
    public class CreateProductSupplyDto
    {
        public int ProductId { get; set; }
        public int SupplyId { get; set; }
        public decimal Quantidade { get; set; }
        public UnidadeMedida UnidadeMedida { get; set; }
    }
}

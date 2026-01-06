using CustoLaser.Domain.Enums;

namespace CustoLaser.Application.DTOs.ProductSupplies
{
    public class UpdateProductSupplyDto
    {
        public int ProductSupplyId { get; set; }

        // ✅ necessário para voltar pra Composição do produto
        public int ProductId { get; set; }

        public decimal Quantidade { get; set; }
        public UnidadeMedida UnidadeMedida { get; set; }
    }
}


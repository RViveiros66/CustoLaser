using CustoLaser.Domain.Enums;

namespace CustoLaser.Application.DTOs.ProdutoInsumos
{
    public class CreateProdutoInsumoDto
    {
        public int ProdutoId { get; set; }
        public int InsumoId { get; set; }
        public decimal Quantidade { get; set; }
        public UnidadeMedida UnidadeMedida { get; set; }
    }
}

using CustoLaser.Domain.Enums;

namespace CustoLaser.Application.DTOs.ProdutoInsumos
{
    public class UpdateProdutoInsumoDto
    {
        public int ProdutoInsumoId { get; set; }

        // ✅ necessário para voltar pra Composição do produto
        public int ProdutoId { get; set; }

        public decimal Quantidade { get; set; }
        public UnidadeMedida UnidadeMedida { get; set; }
    }
}


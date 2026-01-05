using CustoLaser.Application.DTOs.Produtos;

namespace CustoLaser.Application.Interfaces
{
    public interface IProdutoPrecoService
    {
        Task<ProdutoPrecoCalculadoDto> CalculatePriceAsync(int produtoId, decimal margemPercentual);

        Task<List<ProdutoPrecoCalculadoDto>> CalculatePricesAsync(decimal margemPercentual);
    }
}


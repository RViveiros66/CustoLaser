using CustoLaser.Application.DTOs.Produtos;

namespace CustoLaser.Application.Interfaces
{
    public interface IProdutoPrecoService
    {
        Task<ProdutoPrecoCalculadoDto> CalcularPrecoAsync(int produtoId, decimal margemPercentual);

        Task<List<ProdutoPrecoCalculadoDto>> CalcularPrecosAsync(decimal margemPercentual);
    }
}


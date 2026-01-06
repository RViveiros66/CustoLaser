using CustoLaser.Application.DTOs.Products;

namespace CustoLaser.Application.Interfaces
{
    public interface IProductPriceService
    {
        Task<CalculatedProductPriceDto> CalculatePriceAsync(int produtoId, decimal margemPercentual);

        Task<List<CalculatedProductPriceDto>> CalculatePricesAsync(decimal margemPercentual);
    }
}


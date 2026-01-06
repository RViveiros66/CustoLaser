using CustoLaser.Application.DTOs.Products;
using CustoLaser.Application.Interfaces;
using CustoLaser.Domain.Common;

namespace CustoLaser.Application.Services;

public class ProductPriceService : IProductPriceService
{
    private readonly IProductService _produtoService;
    private readonly IProductSupplyService _produtoInsumoService;
    private readonly ISystemParameterService _parametroSistemaService;

    public ProductPriceService(
        IProductService produtoService,
        IProductSupplyService produtoInsumoService,
        ISystemParameterService parametroSistemaService)
    {
        _produtoService = produtoService;
        _produtoInsumoService = produtoInsumoService;
        _parametroSistemaService = parametroSistemaService;
    }

    // =======================
    // Business rules
    // =======================

    public async Task<CalculatedProductPriceDto> CalculatePriceAsync(
        int produtoId,
        decimal margemPercentual)
    {
        if (margemPercentual < 0)
            throw new ArgumentException("A margem não pode ser negativa.", nameof(margemPercentual));

        var produto = await _produtoService.GetByIdAsync(produtoId);
        if (produto is null)
            throw new InvalidOperationException("Produto não encontrado.");

        // 1) Custo de insumos
        var custoInsumos = await _produtoInsumoService.CalculateTotalCostAsync(produtoId);

        // 2) Custo de tempo (máquina + mão de obra)
        var horas = produto.TempoCortePadraoMinutos > 0
            ? produto.TempoCortePadraoMinutos / 60m
            : 0m;

        var custoMaquinaHora =
            (await _parametroSistemaService.GetDecimalValueByKeyAsync(
                ParametroChaves.CustoMaquinaHora)) ?? 0m;

        var custoMaoObraHora =
            (await _parametroSistemaService.GetDecimalValueByKeyAsync(
                ParametroChaves.CustoMaoObraHora)) ?? 0m;

        var custoHoraTotal = custoMaquinaHora + custoMaoObraHora;

        var custoTempo = horas * custoHoraTotal;

        // 3) Custo total
        var custoTotal = custoInsumos + custoTempo;

        // 4) Margem
        var fator = 1 + (margemPercentual / 100m);
        var precoSugerido = custoTotal * fator;
        var lucroEstimado = precoSugerido - custoTotal;

        return new CalculatedProductPriceDto
        {
            ProdutoId = produto.Id,
            Nome = produto.Nome,
            CustoInsumos = Arredondar(custoInsumos),
            CustoTempo = Arredondar(custoTempo),
            CustoTotal = Arredondar(custoTotal),
            MargemPercentual = margemPercentual,
            PrecoSugerido = Arredondar(precoSugerido),
            LucroEstimado = Arredondar(lucroEstimado)
        };
    }

    public async Task<List<CalculatedProductPriceDto>> CalculatePricesAsync(
        decimal margemPercentual)
    {
        if (margemPercentual < 0)
            throw new ArgumentException("A margem não pode ser negativa.", nameof(margemPercentual));

        var produtos = await _produtoService.GetAllAsync();

        var result = new List<CalculatedProductPriceDto>();

        foreach (var produto in produtos)
        {
            var calculado = await CalculatePriceAsync(produto.Id, margemPercentual);
            result.Add(calculado);
        }

        return result;
    }

    // =======================
    // Helpers
    // =======================

    private static decimal Arredondar(decimal valor)
        => Math.Round(valor, 2, MidpointRounding.AwayFromZero);
}



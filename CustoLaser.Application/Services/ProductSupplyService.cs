using AutoMapper;
using CustoLaser.Application.DTOs.ProductSupplies;
using CustoLaser.Application.Interfaces;
using CustoLaser.Domain.Common;
using CustoLaser.Domain.Interfaces.Repositories;
using CustoLaser.Domain.Models;

namespace CustoLaser.Application.Services;

public class ProductSupplyService : IProductSupplyService
{
    private readonly IProductSupplyRepository _produtoInsumoRepository;
    private readonly IProductRepository _produtoRepository;
    private readonly ISupplyRepository _insumoRepository;
    private readonly IMapper _mapper;

    public ProductSupplyService(
        IProductSupplyRepository produtoInsumoRepository,
        IProductRepository produtoRepository,
        ISupplyRepository insumoRepository,
        IMapper mapper)
    {
        _produtoInsumoRepository = produtoInsumoRepository;
        _produtoRepository = produtoRepository;
        _insumoRepository = insumoRepository;
        _mapper = mapper;
    }

    // =======================
    // Queries
    // =======================

    public async Task<IEnumerable<ProductSupplyDto>> GetByProductAsync(int produtoId)
    {
        var itens = await _produtoInsumoRepository.GetByProductAsync(produtoId);
        return _mapper.Map<IEnumerable<ProductSupplyDto>>(itens);
    }

    public async Task<ProductSupplyDto?> GetByIdAsync(int id)
    {
        var entity = await _produtoInsumoRepository.GetByIdAsync(id);
        return _mapper.Map<ProductSupplyDto?>(entity);
    }

    // =======================
    // Commands
    // =======================

    public async Task<ProductSupplyDto> CreateAsync(CreateProductSupplyDto dto)
    {
        if (dto.Quantidade <= 0)
            throw new InvalidOperationException("Invalid quantity.");

        _ = await _produtoRepository.GetByIdAsync(dto.ProductId)
            ?? throw new InvalidOperationException("Produto not found.");

        var insumo = await _insumoRepository.GetByIdAsync(dto.SupplyId)
            ?? throw new InvalidOperationException("Insumo not found.");

        if (!UnidadeMedidaHelper.PodeConverterEntre(dto.UnidadeMedida, insumo.Unidade))
            throw new InvalidOperationException("Incompatible unit.");

        var quantidadeConvertida = UnidadeMedidaHelper.ConverterQuantidade(
            dto.Quantidade,
            dto.UnidadeMedida,
            insumo.Unidade);

        var entity = new ProductSupply(
            dto.ProductId,
            dto.SupplyId,
            quantidadeConvertida,
            insumo.CustoUnitario
        );

        await _produtoInsumoRepository.AddAsync(entity);

        return _mapper.Map<ProductSupplyDto>(entity);
    }

    public async Task<ProductSupplyDto?> UpdateAsync(UpdateProductSupplyDto dto)
    {
        var entity = await _produtoInsumoRepository.GetByIdAsync(dto.ProductSupplyId);
        if (entity is null)
            return null;

        var insumo = await _insumoRepository.GetByIdAsync(entity.SupplyId)
            ?? throw new InvalidOperationException("Insumo not found.");

        if (!UnidadeMedidaHelper.PodeConverterEntre(dto.UnidadeMedida, insumo.Unidade))
            throw new InvalidOperationException("Incompatible unit.");

        var quantidadeConvertida = UnidadeMedidaHelper.ConverterQuantidade(
            dto.Quantidade,
            dto.UnidadeMedida,
            insumo.Unidade);

        entity.AtualizarQuantidade(quantidadeConvertida);
        entity.AtualizarCustoSnapshot(insumo.CustoUnitario);

        await _produtoInsumoRepository.UpdateAsync(entity);

        return _mapper.Map<ProductSupplyDto>(entity);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _produtoInsumoRepository.GetByIdAsync(id);
        if (entity is null)
            return false;

        await _produtoInsumoRepository.DeleteAsync(entity);
        return true;
    }

    // =======================
    // Business rules
    // =======================

    public async Task<decimal> CalculateTotalCostAsync(int produtoId)
    {
        var itens = await _produtoInsumoRepository.GetByProductAsync(produtoId);
        return itens.Sum(i => i.CustoTotalSnapshot);
    }
}



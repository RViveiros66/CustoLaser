using AutoMapper;
using CustoLaser.Application.DTOs.ProdutoInsumos;
using CustoLaser.Application.Interfaces;
using CustoLaser.Domain.Common;
using CustoLaser.Domain.Interfaces.Repositories;
using CustoLaser.Domain.Models;

namespace CustoLaser.Application.Services;

public class ProdutoInsumoService : IProdutoInsumoService
{
    private readonly IProdutoInsumoRepository _produtoInsumoRepository;
    private readonly IProdutoRepository _produtoRepository;
    private readonly ISupplyRepository _insumoRepository;
    private readonly IMapper _mapper;

    public ProdutoInsumoService(
        IProdutoInsumoRepository produtoInsumoRepository,
        IProdutoRepository produtoRepository,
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

    public async Task<IEnumerable<ProdutoInsumoDto>> GetByProdutoAsync(int produtoId)
    {
        var itens = await _produtoInsumoRepository.GetByProdutoAsync(produtoId);
        return _mapper.Map<IEnumerable<ProdutoInsumoDto>>(itens);
    }

    public async Task<ProdutoInsumoDto?> GetByIdAsync(int id)
    {
        var entity = await _produtoInsumoRepository.GetByIdAsync(id);
        return _mapper.Map<ProdutoInsumoDto?>(entity);
    }

    // =======================
    // Commands
    // =======================

    public async Task<ProdutoInsumoDto> CreateAsync(CreateProdutoInsumoDto dto)
    {
        if (dto.Quantidade <= 0)
            throw new InvalidOperationException("Invalid quantity.");

        _ = await _produtoRepository.GetByIdAsync(dto.ProdutoId)
            ?? throw new InvalidOperationException("Produto not found.");

        var insumo = await _insumoRepository.GetByIdAsync(dto.InsumoId)
            ?? throw new InvalidOperationException("Insumo not found.");

        if (!UnidadeMedidaHelper.PodeConverterEntre(dto.UnidadeMedida, insumo.Unidade))
            throw new InvalidOperationException("Incompatible unit.");

        var quantidadeConvertida = UnidadeMedidaHelper.ConverterQuantidade(
            dto.Quantidade,
            dto.UnidadeMedida,
            insumo.Unidade);

        var entity = new ProdutoInsumo(
            dto.ProdutoId,
            dto.InsumoId,
            quantidadeConvertida,
            insumo.CustoUnitario
        );

        await _produtoInsumoRepository.AddAsync(entity);

        return _mapper.Map<ProdutoInsumoDto>(entity);
    }

    public async Task<ProdutoInsumoDto?> UpdateAsync(UpdateProdutoInsumoDto dto)
    {
        var entity = await _produtoInsumoRepository.GetByIdAsync(dto.ProdutoInsumoId);
        if (entity is null)
            return null;

        var insumo = await _insumoRepository.GetByIdAsync(entity.InsumoId)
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

        return _mapper.Map<ProdutoInsumoDto>(entity);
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
        var itens = await _produtoInsumoRepository.GetByProdutoAsync(produtoId);
        return itens.Sum(i => i.CustoTotalSnapshot);
    }
}



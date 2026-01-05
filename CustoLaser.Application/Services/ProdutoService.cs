using AutoMapper;
using CustoLaser.Application.DTOs.Produtos;
using CustoLaser.Application.Interfaces;
using CustoLaser.Domain.Interfaces.Repositories;
using CustoLaser.Domain.Models;

namespace CustoLaser.Application.Services;

public class ProdutoService : IProdutoService
{
    private readonly IProdutoRepository _repository;
    private readonly IMapper _mapper;

    public ProdutoService(
        IProdutoRepository repository,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    // ---------------- Queries ----------------

    public async Task<List<ProdutoDto>> GetAllAsync()
    {
        var produtos = await _repository.GetAtivosAsync();
        return _mapper.Map<List<ProdutoDto>>(produtos);
    }

    public async Task<ProdutoDto?> GetByIdAsync(int id)
    {
        var produto = await _repository.GetByIdWithInsumosAsync(id);
        return _mapper.Map<ProdutoDto?>(produto);
    }

    public async Task<ProdutoDto?> GetByNameAsync(string nome)
    {
        var produto = await _repository.GetByNomeAsync(nome);
        return _mapper.Map<ProdutoDto?>(produto);
    }

    // ---------------- Commands ----------------

    public async Task CreateAsync(CreateProdutoDto dto)
    {
        var produto = Produto.Criar(
            dto.Nome,
            dto.AlturaMm,
            dto.LarguraMm,
            dto.TempoCortePadraoMinutos,
            dto.MaquinaId,
            dto.Descricao
        );

        await _repository.AddAsync(produto);
    }

    public async Task UpdateAsync(int id, UpdateProdutoDto dto)
    {
        var produto = await _repository.GetByIdWithInsumosAsync(id);
        if (produto is null)
            throw new InvalidOperationException("Produto not found.");

        produto.Atualizar(
            dto.Nome,
            dto.AlturaMm,
            dto.LarguraMm,
            dto.TempoCortePadraoMinutos,
            dto.Descricao
        );

        await _repository.UpdateAsync(produto);
    }

    public async Task DeleteAsync(int id)
    {
        var produto = await _repository.GetByIdAsync(id);
        if (produto is null)
            throw new InvalidOperationException("Produto not found.");

        await _repository.DeleteAsync(id);
    }

    // ---------------- Business rules ----------------

    public async Task<decimal> CalculateTotalCostAsync(int produtoId)
    {
        var produto = await _repository.GetByIdWithInsumosAsync(produtoId);
        if (produto is null)
            throw new InvalidOperationException("Produto not found.");

        return produto.Insumos.Sum(i =>
            i.Quantidade * i.CustoUnitarioSnapshot);
    }
}

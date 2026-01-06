using AutoMapper;
using CustoLaser.Application.DTOs.Products;
using CustoLaser.Application.Interfaces;
using CustoLaser.Domain.Interfaces.Repositories;
using CustoLaser.Domain.Models;

namespace CustoLaser.Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;
    private readonly IMapper _mapper;

    public ProductService(
        IProductRepository repository,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    // ---------------- Queries ----------------

    public async Task<List<ProductDto>> GetAllAsync()
    {
        var produtos = await _repository.GetActivsAsync();
        return _mapper.Map<List<ProductDto>>(produtos);
    }

    public async Task<ProductDto?> GetByIdAsync(int id)
    {
        var produto = await _repository.GetByIdWithSuppliesAsync(id);
        return _mapper.Map<ProductDto?>(produto);
    }

    public async Task<ProductDto?> GetByNameAsync(string nome)
    {
        var produto = await _repository.GetByNameAsync(nome);
        return _mapper.Map<ProductDto?>(produto);
    }

    // ---------------- Commands ----------------

    public async Task CreateAsync(CreateProductDto dto)
    {
        var produto = Product.Criar(
            dto.Nome,
            dto.AlturaMm,
            dto.LarguraMm,
            dto.TempoCortePadraoMinutos,
            dto.MaquinaId,
            dto.Description
        );

        await _repository.AddAsync(produto);
    }

    public async Task UpdateAsync(int id, UpdateProductDto dto)
    {
        var produto = await _repository.GetByIdWithSuppliesAsync(id);
        if (produto is null)
            throw new InvalidOperationException("Produto not found.");

        produto.Atualizar(
            dto.Nome,
            dto.AlturaMm,
            dto.LarguraMm,
            dto.TempoCortePadraoMinutos,
            dto.Description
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
        var produto = await _repository.GetByIdWithSuppliesAsync(produtoId);
        if (produto is null)
            throw new InvalidOperationException("Produto not found.");

        return produto.Insumos.Sum(i =>
            i.Quantidade * i.CustoUnitarioSnapshot);
    }
}

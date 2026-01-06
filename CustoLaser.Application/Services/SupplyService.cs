using AutoMapper;
using CustoLaser.Application.DTOs.Supplies;
using CustoLaser.Application.Interfaces;
using CustoLaser.Domain.Interfaces.Repositories;
using CustoLaser.Domain.Models;

namespace CustoLaser.Application.Services;

public class SupplyService : ISuppplyService
{
    private readonly ISupplyRepository _repository;
    private readonly IMapper _mapper;

    public SupplyService(
        ISupplyRepository repository,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    // ---------------- CRUD ----------------

    public async Task<List<SupplyDto>> GetAllAsync()
    {
        var list = await _repository.GetAllAsync();
        return _mapper.Map<List<SupplyDto>>(list);
    }

    public async Task<SupplyDto?> GetByIdAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        return _mapper.Map<SupplyDto?>(entity);
    }

    public async Task CreateAsync(CreateSupplyDto dto)
    {
        var exists = (await _repository.GetAllAsync())
            .Any(i => i.Nome == dto.Nome);

        if (exists)
            throw new InvalidOperationException("An insumo with this name already exists.");

        var entity = Supply.Criar(
            dto.Nome,
            dto.Tipo,
            dto.Unidade,
            dto.PrecoUnitario,
            dto.Estoque,
            dto.Observacao
        );

        await _repository.AddAsync(entity);
    }

    public async Task UpdateAsync(int id, UpdateSupplyDto dto)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity is null)
            throw new InvalidOperationException("Insumo not found.");

        var exists = (await _repository.GetAllAsync())
            .Any(i => i.Nome == dto.Nome && i.Id != id);

        if (exists)
            throw new InvalidOperationException("Another insumo with this name already exists.");

        entity.Atualizar(
            dto.Nome,
            dto.Tipo,
            dto.Unidade,
            dto.PrecoUnitario,
            dto.Estoque,
            dto.Observacao
        );

        await _repository.UpdateAsync(entity);
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity is null)
            throw new InvalidOperationException("Insumo not found.");

        await _repository.DeleteAsync(id);
    }
}

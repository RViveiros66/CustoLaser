using AutoMapper;
using CustoLaser.Application.DTOs.Insumos;
using CustoLaser.Application.Interfaces;
using CustoLaser.Domain.Interfaces.Repositories;
using CustoLaser.Domain.Models;

namespace CustoLaser.Application.Services;

public class InsumoService : IInsumoService
{
    private readonly IInsumoRepository _repository;
    private readonly IMapper _mapper;

    public InsumoService(
        IInsumoRepository repository,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    // ---------------- CRUD ----------------

    public async Task<List<InsumoDto>> GetAllAsync()
    {
        var list = await _repository.GetAllAsync();
        return _mapper.Map<List<InsumoDto>>(list);
    }

    public async Task<InsumoDto?> GetByIdAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        return _mapper.Map<InsumoDto?>(entity);
    }

    public async Task CreateAsync(CreateInsumoDto dto)
    {
        var exists = (await _repository.GetAllAsync())
            .Any(i => i.Nome == dto.Nome);

        if (exists)
            throw new InvalidOperationException("An insumo with this name already exists.");

        var entity = Insumo.Criar(
            dto.Nome,
            dto.Tipo,
            dto.Unidade,
            dto.PrecoUnitario,
            dto.Estoque,
            dto.Observacao
        );

        await _repository.AddAsync(entity);
    }

    public async Task UpdateAsync(int id, UpdateInsumoDto dto)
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

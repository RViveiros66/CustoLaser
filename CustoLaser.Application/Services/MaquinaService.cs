using AutoMapper;
using CustoLaser.Application.DTOs.Maquinas;
using CustoLaser.Application.Interfaces;
using CustoLaser.Domain.Interfaces.Repositories;
using CustoLaser.Domain.Models;

namespace CustoLaser.Application.Services;

public class MaquinaService : IMaquinaService
{
    private readonly IMaquinaRepository _repository;
    private readonly IMapper _mapper;

    public MaquinaService(
        IMaquinaRepository repository,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<MaquinaDto>> GetAllAsync()
    {
        var list = await _repository.GetAllAsync();
        return _mapper.Map<List<MaquinaDto>>(list);
    }

    public async Task<MaquinaDto?> GetByIdAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        return _mapper.Map<MaquinaDto?>(entity);
    }

    public async Task CreateAsync(CreateMaquinaDto dto)
    {
        var entity = new Maquina
        {
            Nome = dto.Nome
        };

        await _repository.AddAsync(entity);
    }

    public async Task UpdateAsync(int id, UpdateMaquinaDto dto)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity is null)
            throw new InvalidOperationException("Máquina não encontrada.");

        entity.Nome = dto.Nome;

        await _repository.UpdateAsync(entity);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity is null)
            return false;

        await _repository.DeleteAsync(id);
        return true;
    }
}





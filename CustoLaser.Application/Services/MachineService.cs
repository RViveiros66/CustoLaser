using AutoMapper;
using CustoLaser.Application.DTOs.Machines;
using CustoLaser.Application.Interfaces;
using CustoLaser.Domain.Interfaces.Repositories;
using CustoLaser.Domain.Models;

namespace CustoLaser.Application.Services;

public class MachineService : IMachineService
{
    private readonly IMachineRepository _repository;
    private readonly IMapper _mapper;

    public MachineService(
        IMachineRepository repository,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<MachineDto>> GetAllAsync()
    {
        var list = await _repository.GetAllAsync();
        return _mapper.Map<List<MachineDto>>(list);
    }

    public async Task<MachineDto?> GetByIdAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        return _mapper.Map<MachineDto?>(entity);
    }

    public async Task CreateAsync(CreateMachineDto dto)
    {
        var entity = new Machine
        {
            Nome = dto.Nome
        };

        await _repository.AddAsync(entity);
    }

    public async Task UpdateAsync(int id, UpdateMachineDto dto)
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





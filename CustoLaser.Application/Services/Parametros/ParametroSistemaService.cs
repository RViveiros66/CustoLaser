using AutoMapper;
using CustoLaser.Application.DTOs.Parametros.ParametroSistema;
using CustoLaser.Domain.Interfaces.Repositories;
using CustoLaser.Domain.Models;

namespace CustoLaser.Application.Services.Parametros;

public class ParametroSistemaService : IParametroSistemaService
{
    private readonly IParametroSistemaRepository _repository;
    private readonly IMapper _mapper;

    public ParametroSistemaService(
        IParametroSistemaRepository repository,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    // =======================
    // CRUD
    // =======================

    public async Task<IEnumerable<ParametroSistemaDto>> GetAllAsync()
    {
        var list = await _repository.GetAllAsync();
        return _mapper.Map<List<ParametroSistemaDto>>(list);
    }

    public async Task<ParametroSistemaDto?> GetByIdAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        return _mapper.Map<ParametroSistemaDto?>(entity);
    }

    public async Task<int> CreateAsync(CreateParametroSistemaDto dto)
    {
        var entity = _mapper.Map<ParametroSistema>(dto);
        await _repository.AddAsync(entity);
        return entity.ParametroSistemaId; // ou entity.Id, dependendo do nome
    }

    public async Task UpdateAsync(int id, UpdateParametroSistemaDto dto)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity is null)
            throw new InvalidOperationException("Parâmetro do sistema não encontrado.");

        _mapper.Map(dto, entity);
        await _repository.UpdateAsync(entity);
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity is null)
            throw new InvalidOperationException("Parâmetro do sistema não encontrado.");

        await _repository.DeleteAsync(id);
    }

    public async Task<ParametroSistemaDto?> GetByKeyAsync(string key)
    {
        var entity = await _repository.GetByKeyAsync(key);
        return entity is null ? null : _mapper.Map<ParametroSistemaDto>(entity);
    }

    // =======================
    // Business
    // =======================

    public async Task<decimal?> GetDecimalValueByKeyAsync(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("Key cannot be empty.", nameof(key));

        var parametro = await _repository.GetActiveByKeyAsync(key.Trim());
        return parametro?.ValorDecimal;
    }

    public async Task UpdateDecimalValueByKeyAsync(string key, decimal newValue)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("Key cannot be empty.", nameof(key));

        var parametro = await _repository.GetByKeyAsync(key.Trim());
        if (parametro is null)
            throw new InvalidOperationException(
                $"System parameter with key '{key}' was not found.");

        parametro.ValorDecimal = newValue;

        await _repository.UpdateAsync(parametro);
    }
}
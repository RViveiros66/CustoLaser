using AutoMapper;
using CustoLaser.Application.DTOs.Parametros.CategoriaParametro;
using CustoLaser.Domain.Interfaces.Repositories;
using CustoLaser.Domain.Models;

public class CategoriaParametroService : ICategoriaParametroService
{
    private readonly ICategoriaParametroRepository _repository;
    private readonly IMapper _mapper;

    public CategoriaParametroService(
        ICategoriaParametroRepository repository,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<CategoriaParametroDto>> GetAllAsync()
    {
        var list = await _repository.GetAllAsync();
        return _mapper.Map<List<CategoriaParametroDto>>(list);
    }

    public async Task<CategoriaParametroDto?> GetByIdAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        return _mapper.Map<CategoriaParametroDto?>(entity);
    }

    public async Task CreateAsync(CreateCategoriaParametroDto dto)
    {
        var entity = _mapper.Map<CategoriaParametro>(dto);
        await _repository.AddAsync(entity);
    }

    public async Task UpdateAsync(int id, UpdateCategoriaParametroDto dto)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity is null)
            throw new InvalidOperationException("Categoria de parâmetro não encontrada.");

        _mapper.Map(dto, entity);
        await _repository.UpdateAsync(entity);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var exists = await _repository.GetByIdAsync(id);
        if (exists is null)
            return false;

        await _repository.DeleteAsync(id);
        return true;
    }
}




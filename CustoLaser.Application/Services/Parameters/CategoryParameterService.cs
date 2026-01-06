using AutoMapper;
using CustoLaser.Application.DTOs.Parameters.ParameterCategories;
using CustoLaser.Domain.Interfaces.Repositories;
using CustoLaser.Domain.Models;

public class CategoryParameterService : ICategoryParameterService
{
    private readonly ICategoryParameterRepository _repository;
    private readonly IMapper _mapper;

    public CategoryParameterService(
        ICategoryParameterRepository repository,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<ParameterCategoryDto>> GetAllAsync()
    {
        var list = await _repository.GetAllAsync();
        return _mapper.Map<List<ParameterCategoryDto>>(list);
    }

    public async Task<ParameterCategoryDto?> GetByIdAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        return _mapper.Map<ParameterCategoryDto?>(entity);
    }

    public async Task CreateAsync(CreateParameterCategoryDto dto)
    {
        var entity = _mapper.Map<CategorieParameter>(dto);
        await _repository.AddAsync(entity);
    }

    public async Task UpdateAsync(int id, UpdateParameterCategoryDto dto)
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




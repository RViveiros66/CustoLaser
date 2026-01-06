using CustoLaser.Application.DTOs.Parameters.ParameterCategories;

public interface ICategoryParameterService
{
    Task<List<ParameterCategoryDto>> GetAllAsync();
    Task<ParameterCategoryDto?> GetByIdAsync(int id);
    Task CreateAsync(CreateParameterCategoryDto dto);
    Task UpdateAsync(int id, UpdateParameterCategoryDto dto);
    Task<bool> DeleteAsync(int id);
}
using CustoLaser.Application.DTOs.Parameters.SystemParameters;

public interface ISystemParameterService
{
    Task<IEnumerable<SystemParameterDto>> GetAllAsync();
    Task<SystemParameterDto?> GetByIdAsync(int id);

    Task<SystemParameterDto?> GetByKeyAsync(string key);
    Task<decimal?> GetDecimalValueByKeyAsync(string key);

    Task<int> CreateAsync(CreateParametroSistemaDto dto);
    Task UpdateAsync(int id, UpdateSystemParameterDto dto);
    Task DeleteAsync(int id);
}



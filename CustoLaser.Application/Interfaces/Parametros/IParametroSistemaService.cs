using CustoLaser.Application.DTOs.Parametros.ParametroSistema;

public interface IParametroSistemaService
{
    Task<IEnumerable<ParametroSistemaDto>> GetAllAsync();
    Task<ParametroSistemaDto?> GetByIdAsync(int id);

    Task<ParametroSistemaDto?> GetByKeyAsync(string key);
    Task<decimal?> GetDecimalValueByKeyAsync(string key);

    Task<int> CreateAsync(CreateParametroSistemaDto dto);
    Task UpdateAsync(int id, UpdateParametroSistemaDto dto);
    Task DeleteAsync(int id);
}



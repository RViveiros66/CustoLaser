using CustoLaser.Application.DTOs.Parametros.ParametroSistema;

public interface IParametroSistemaService
{
    Task<ParametroSistemaDto?> GetByKeyAsync(string key);
    Task<decimal?> GetDecimalValueByKeyAsync(string key);
    Task UpdateAsync(UpdateParametroSistemaDto dto);
    Task DeleteAsync(int id);
}


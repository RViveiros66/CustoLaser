using CustoLaser.Application.DTOs.Parametros.CategoriaParametro;

public interface ICategoriaParametroService
{
    Task<List<CategoriaParametroDto>> GetAllAsync();
    Task<CategoriaParametroDto?> GetByIdAsync(int id);
    Task CreateAsync(CreateCategoriaParametroDto dto);
    Task UpdateAsync(int id, UpdateCategoriaParametroDto dto);
    Task<bool> DeleteAsync(int id);
}
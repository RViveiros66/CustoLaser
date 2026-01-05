using CustoLaser.Application.DTOs.Insumos;

public interface IInsumoService
{
    Task<List<InsumoDto>> GetAllAsync();
    Task<InsumoDto?> GetByIdAsync(int id);
    Task CreateAsync(CreateInsumoDto dto);
    Task UpdateAsync(int id, UpdateInsumoDto dto);
    Task DeleteAsync(int id);
}


using CustoLaser.Application.DTOs.Maquinas;

namespace CustoLaser.Application.Interfaces;

public interface IMaquinaService
{
    Task<List<MaquinaDto>> GetAllAsync();
    Task<MaquinaDto?> GetByIdAsync(int id);
    Task CreateAsync(CreateMaquinaDto dto);
    Task UpdateAsync(int id, UpdateMaquinaDto dto);
    Task<bool> DeleteAsync(int id);
}


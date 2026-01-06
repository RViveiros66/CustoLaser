using CustoLaser.Application.DTOs.Machines;

namespace CustoLaser.Application.Interfaces;

public interface IMachineService
{
    Task<List<MachineDto>> GetAllAsync();
    Task<MachineDto?> GetByIdAsync(int id);
    Task CreateAsync(CreateMachineDto dto);
    Task UpdateAsync(int id, UpdateMachineDto dto);
    Task<bool> DeleteAsync(int id);
}


using CustoLaser.Domain.Models;

public interface IMachineRepository
{
    Task<List<Machine>> GetAllAsync();
    Task<Machine?> GetByIdAsync(int id);
    Task AddAsync(Machine maquina);
    Task UpdateAsync(Machine maquina);
    Task DeleteAsync(int id);
}


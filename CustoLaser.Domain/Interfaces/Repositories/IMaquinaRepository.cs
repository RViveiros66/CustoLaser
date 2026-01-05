using CustoLaser.Domain.Models;

public interface IMaquinaRepository
{
    Task<List<Maquina>> GetAllAsync();
    Task<Maquina?> GetByIdAsync(int id);
    Task AddAsync(Maquina maquina);
    Task UpdateAsync(Maquina maquina);
    Task DeleteAsync(int id);
}


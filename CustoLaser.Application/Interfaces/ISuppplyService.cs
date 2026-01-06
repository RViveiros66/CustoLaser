using CustoLaser.Application.DTOs.Supplies;

public interface ISuppplyService
{
    Task<List<SupplyDto>> GetAllAsync();
    Task<SupplyDto?> GetByIdAsync(int id);
    Task CreateAsync(CreateSupplyDto dto);
    Task UpdateAsync(int id, UpdateSupplyDto dto);
    Task DeleteAsync(int id);
}


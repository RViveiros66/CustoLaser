using CustoLaser.Domain.Interfaces.Repositories;
using CustoLaser.Domain.Models;
using CustoLaser.Infra.Context;
using Microsoft.EntityFrameworkCore;

public class CategoryParameterRepository : ICategoryParameterRepository
{
    private readonly AppDbContext _context;

    public CategoryParameterRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<CategorieParameter>> GetAllAsync()
        => await _context.CategoriaParametros.ToListAsync();

    public async Task<CategorieParameter?> GetByIdAsync(int id)
        => await _context.CategoriaParametros.FindAsync(id);

    public async Task<CategorieParameter> AddAsync(CategorieParameter entity)
    {
        await _context.CategoriaParametros.AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<CategorieParameter> UpdateAsync(CategorieParameter entity)
    {
        _context.CategoriaParametros.Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await GetByIdAsync(id);
        if (entity == null) return false;

        _context.CategoriaParametros.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}
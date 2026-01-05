using CustoLaser.Domain.Interfaces.Repositories;
using CustoLaser.Domain.Models;
using CustoLaser.Infra.Context;
using Microsoft.EntityFrameworkCore;

public class CategoriaParametroRepository : ICategoriaParametroRepository
{
    private readonly AppDbContext _context;

    public CategoriaParametroRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<CategoriaParametro>> GetAllAsync()
        => await _context.CategoriaParametros.ToListAsync();

    public async Task<CategoriaParametro?> GetByIdAsync(int id)
        => await _context.CategoriaParametros.FindAsync(id);

    public async Task<CategoriaParametro> AddAsync(CategoriaParametro entity)
    {
        await _context.CategoriaParametros.AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<CategoriaParametro> UpdateAsync(CategoriaParametro entity)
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
using CustoLaser.Domain.Interfaces.Repositories;
using CustoLaser.Domain.Models;
using CustoLaser.Infra.Context;
using Microsoft.EntityFrameworkCore;

namespace CustoLaser.Infra.Repositories;

public class SuppplyRepository : ISupplyRepository
{
    private readonly AppDbContext _context;

    public SuppplyRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Insumo>> GetAllAsync()
    {
        return await _context.Insumos.ToListAsync();
    }

    public async Task<Insumo?> GetByIdAsync(int id)
    {
        return await _context.Insumos.FindAsync(id);
    }

    public async Task<Insumo> AddAsync(Insumo entity)
    {
        _context.Insumos.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<Insumo> UpdateAsync(Insumo entity)
    {
        _context.Insumos.Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _context.Insumos.FindAsync(id);
        if (entity == null)
            return false;

        _context.Insumos.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> NomeJaExisteAsync(string nome)
    {
        return await _context.Insumos.AnyAsync(i => i.Nome == nome);
    }
}


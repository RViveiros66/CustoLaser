using CustoLaser.Domain.Interfaces.Repositories;
using CustoLaser.Domain.Models;
using CustoLaser.Infra.Context;
using Microsoft.EntityFrameworkCore;

namespace CustoLaser.Infra.Repositories.Parametros;

public class SystemParameterRepository : ISystemParameterRepository
{
    private readonly AppDbContext _context;

    public SystemParameterRepository(AppDbContext context)
    {
        _context = context;
    }

    // =======================
    // CRUD
    // =======================

    public async Task AddAsync(ParameterSystem entity)
    {
        _context.ParametrosSistema.Add(entity);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(ParameterSystem entity)
    {
        _context.ParametrosSistema.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _context.ParametrosSistema.FindAsync(id);
        if (entity is null)
            return;

        _context.ParametrosSistema.Remove(entity);
        await _context.SaveChangesAsync();
    }

    public async Task<ParameterSystem?> GetByIdAsync(int id)
    {
        return await _context.ParametrosSistema
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<List<ParameterSystem>> GetAllAsync()
    {
        return await _context.ParametrosSistema
            .AsNoTracking()
            .ToListAsync();
    }

    // =======================
    // Queries by Key
    // =======================

    public async Task<ParameterSystem?> GetByKeyAsync(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
            return null;

        var normalizedKey = key.Trim();

        return await _context.ParametrosSistema
            .AsNoTracking()
            .FirstOrDefaultAsync(p =>
                p.Chave != null &&
                p.Chave.Trim().Equals(normalizedKey, StringComparison.OrdinalIgnoreCase));
    }

    public async Task<ParameterSystem?> GetActiveByKeyAsync(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
            return null;

        var normalizedKey = key.Trim();

        return await _context.ParametrosSistema
            .AsNoTracking()
            .FirstOrDefaultAsync(p =>
                p.Ativo &&
                p.Chave != null &&
                p.Chave.Trim().Equals(normalizedKey, StringComparison.OrdinalIgnoreCase));
    }
}


using CustoLaser.Domain.Interfaces.Repositories;
using CustoLaser.Domain.Models;
using CustoLaser.Infra.Context;
using Microsoft.EntityFrameworkCore;

namespace CustoLaser.Infra.Repositories.Parametros;

public class ParametroSistemaRepository : IParametroSistemaRepository
{
    private readonly AppDbContext _context;

    public ParametroSistemaRepository(AppDbContext context)
    {
        _context = context;
    }

    // =======================
    // CRUD
    // =======================

    public async Task AddAsync(ParametroSistema entity)
    {
        _context.ParametrosSistema.Add(entity);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(ParametroSistema entity)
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

    public async Task<ParametroSistema?> GetByIdAsync(int id)
    {
        return await _context.ParametrosSistema
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<List<ParametroSistema>> GetAllAsync()
    {
        return await _context.ParametrosSistema
            .AsNoTracking()
            .ToListAsync();
    }

    // =======================
    // Queries by Key
    // =======================

    public async Task<ParametroSistema?> GetByKeyAsync(string key)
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

    public async Task<ParametroSistema?> GetActiveByKeyAsync(string key)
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


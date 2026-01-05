using CustoLaser.Domain.Entities;
using CustoLaser.Domain.Interfaces.Repositories;
using CustoLaser.Domain.Models;
using CustoLaser.Infra.Context;
using Microsoft.EntityFrameworkCore;

namespace CustoLaser.Infra.Repositories
{
    public class MaquinaRepository : IMaquinaRepository
    {
        private readonly AppDbContext _context;

        public MaquinaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Maquina>> GetAllAsync()
        {
            return await _context.Maquinas.ToListAsync();
        }

        public async Task<Maquina?> GetByIdAsync(int id)
        {
            return await _context.Maquinas.FindAsync(id);
        }

        public async Task AddAsync(Maquina maquina)
        {
            await _context.Maquinas.AddAsync(maquina);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Maquina maquina)
        {
            _context.Maquinas.Update(maquina);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var maquina = await _context.Maquinas.FindAsync(id);
            if (maquina == null) return;

            _context.Maquinas.Remove(maquina);
            await _context.SaveChangesAsync();
        }
    }
}




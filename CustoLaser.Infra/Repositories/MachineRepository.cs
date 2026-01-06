using CustoLaser.Domain.Entities;
using CustoLaser.Domain.Interfaces.Repositories;
using CustoLaser.Domain.Models;
using CustoLaser.Infra.Context;
using Microsoft.EntityFrameworkCore;

namespace CustoLaser.Infra.Repositories
{
    public class MachineRepository : IMachineRepository
    {
        private readonly AppDbContext _context;

        public MachineRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Machine>> GetAllAsync()
        {
            return await _context.Maquinas.ToListAsync();
        }

        public async Task<Machine?> GetByIdAsync(int id)
        {
            return await _context.Maquinas.FindAsync(id);
        }

        public async Task AddAsync(Machine maquina)
        {
            await _context.Maquinas.AddAsync(maquina);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Machine maquina)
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




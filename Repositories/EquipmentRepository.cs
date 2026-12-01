
using Microsoft.EntityFrameworkCore;
using RentIt.Models;
using RentIt.Repositories.Interfaces;

namespace RentIt.Repositories
{
    public class EquipmentRepository : IEquipmentRepository
    {
        private readonly ApplicationDbContext _context;

        public EquipmentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Equipment>> GetAllAsync()
        {
            return await _context.Equipments
                .Include(e => e.Category)
                .ToListAsync();
        }

        public async Task<Equipment?> GetByIdAsync(int id)
        {
            return await _context.Equipments
                .Include(e => e.Category)
                .FirstOrDefaultAsync(e => e.EquipmentId == id);
        }

        public async Task AddAsync(Equipment equipment)
        {
            _context.Equipments.Add(equipment);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Equipment equipment)
        {
            var existingEquipment = await _context.Equipments
                .FirstOrDefaultAsync(e => e.EquipmentId == equipment.EquipmentId);

            if (existingEquipment == null)
                return;

            existingEquipment.Name = equipment.Name;
            existingEquipment.Description = equipment.Description;
            existingEquipment.DailyRate = equipment.DailyRate;
            existingEquipment.DepositAmount = equipment.DepositAmount;
            existingEquipment.IsAvailable = equipment.IsAvailable;
            existingEquipment.CategoryId = equipment.CategoryId;
            existingEquipment.ImageUrl = equipment.ImageUrl;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var equipment = await _context.Equipments
                .FindAsync(id);

            if (equipment != null)
            {
                _context.Equipments.Remove(equipment);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Equipments
                .AnyAsync(e => e.EquipmentId == id);
        }
    }
}

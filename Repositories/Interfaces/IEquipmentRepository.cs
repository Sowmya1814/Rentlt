
using RentIt.Models;

namespace RentIt.Repositories.Interfaces
{
    public interface IEquipmentRepository
    {
        Task<List<Equipment>> GetAllAsync();

        Task<Equipment?> GetByIdAsync(int id);

        Task AddAsync(Equipment equipment);

        Task UpdateAsync(Equipment equipment);

        Task DeleteAsync(int id);

        Task<bool> ExistsAsync(int id);
    }
}

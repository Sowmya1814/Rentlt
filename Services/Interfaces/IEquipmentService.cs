
using RentIt.Models;

namespace RentIt.Services.Interfaces
{
    public interface IEquipmentService
    {
        Task<List<Equipment>> GetAllAsync();

        Task<Equipment?> GetByIdAsync(int id);

        Task AddAsync(Equipment equipment);

        Task UpdateAsync(Equipment equipment);

        Task DeleteAsync(int id);

        Task<bool> ExistsAsync(int id);
    }
}

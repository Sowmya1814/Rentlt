using RentIt.Models;
using RentIt.Repositories.Interfaces;
using RentIt.Services.Interfaces;

namespace RentIt.Services
{
    public delegate void EquipmentAddedEventHandler(
        object? sender, Equipment equipment);

    public class EquipmentService : IEquipmentService
    {
        private readonly IEquipmentRepository _repository;

        public EquipmentService(IEquipmentRepository repository)
        {
            _repository = repository;
            EquipmentAdded += WriteEquipmentAddedMessage;
        }

        public async Task<List<Equipment>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Equipment?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task AddAsync(Equipment equipment)
        {
            await _repository.AddAsync(equipment);
            EquipmentAdded?.Invoke(this, equipment);
        }

        public async Task UpdateAsync(Equipment equipment)
        {
            await _repository.UpdateAsync(equipment);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _repository.ExistsAsync(id);
        }

        public event EquipmentAddedEventHandler? EquipmentAdded;

        private static void WriteEquipmentAddedMessage(
            object? sender, Equipment equipment)
        {
            Console.WriteLine($"New equipment added: {equipment.Name}");
        }
    }
}
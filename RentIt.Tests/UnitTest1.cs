
using Moq;
using RentIt.Models;
using RentIt.Repositories.Interfaces;
using RentIt.Services;
using Xunit;

namespace RentIt.Tests
{
    public class EquipmentServiceTests
    {
        private readonly Mock<IEquipmentRepository> _repositoryMock;
        private readonly EquipmentService _service;

        public EquipmentServiceTests()
        {
            _repositoryMock = new Mock<IEquipmentRepository>();
            _service = new EquipmentService(_repositoryMock.Object);
        }

        private static Equipment CreateEquipment(int id = 1)
        {
            return new Equipment
            {
                EquipmentId = id,
                Name = "Canon Camera",
                Description = "Digital camera",
                DailyRate = 500,
                DepositAmount = 1000,
                ImageUrl = "camera.jpg",
                IsAvailable = true,
                CategoryId = 1
            };
        }

        [Fact]
        public async Task GetAllAsync_ReturnsEquipmentList()
        {
            var equipment = new List<Equipment> { CreateEquipment() };
            _repositoryMock.Setup(r => r.GetAllAsync())
                .ReturnsAsync(equipment);

            var result = await _service.GetAllAsync();

            Assert.Single(result);
            Assert.Equal("Canon Camera", result[0].Name);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsEmptyList()
        {
            _repositoryMock.Setup(r => r.GetAllAsync())
                .ReturnsAsync(new List<Equipment>());

            var result = await _service.GetAllAsync();

            Assert.Empty(result);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsEquipment()
        {
            var equipment = CreateEquipment(5);
            _repositoryMock.Setup(r => r.GetByIdAsync(5))
                .ReturnsAsync(equipment);

            var result = await _service.GetByIdAsync(5);

            Assert.NotNull(result);
            Assert.Equal(5, result.EquipmentId);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsNullWhenNotFound()
        {
            _repositoryMock.Setup(r => r.GetByIdAsync(99))
                .ReturnsAsync((Equipment?)null);

            var result = await _service.GetByIdAsync(99);

            Assert.Null(result);
        }

        [Fact]
        public async Task AddAsync_CallsRepository()
        {
            var equipment = CreateEquipment();

            await _service.AddAsync(equipment);

            _repositoryMock.Verify(
                r => r.AddAsync(equipment), Times.Once);
        }

        [Fact]
        public async Task AddAsync_RaisesEquipmentAddedEvent()
        {
            var equipment = CreateEquipment();
            Equipment? eventEquipment = null;

            _service.EquipmentAdded +=
                (sender, addedEquipment) => eventEquipment = addedEquipment;

            await _service.AddAsync(equipment);

            Assert.Same(equipment, eventEquipment);
        }

        [Fact]
        public async Task UpdateAsync_CallsRepository()
        {
            var equipment = CreateEquipment();

            await _service.UpdateAsync(equipment);

            _repositoryMock.Verify(
                r => r.UpdateAsync(equipment), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_CallsRepository()
        {
            await _service.DeleteAsync(5);

            _repositoryMock.Verify(
                r => r.DeleteAsync(5), Times.Once);
        }

        [Fact]
        public async Task ExistsAsync_ReturnsTrue()
        {
            _repositoryMock.Setup(r => r.ExistsAsync(1))
                .ReturnsAsync(true);

            var result = await _service.ExistsAsync(1);

            Assert.True(result);
        }

        [Fact]
        public async Task ExistsAsync_ReturnsFalse()
        {
            _repositoryMock.Setup(r => r.ExistsAsync(99))
                .ReturnsAsync(false);

            var result = await _service.ExistsAsync(99);

            Assert.False(result);
        }
    }
}

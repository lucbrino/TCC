using BuffetRental.DTOs;
using BuffetRental.Exceptions;
using BuffetRental.Models.Entities;
using BuffetRental.Repositories.Interfaces;
using BuffetRental.Services;
using Moq;
using Xunit;

namespace BuffetRental.Tests.Services
{
    public class ItemServiceTests
    {
        private readonly Mock<IItemRepository> _repositoryMock;
        private readonly ItemService _itemService;

        public ItemServiceTests()
        {
            _repositoryMock = new Mock<IItemRepository>();
            _itemService = new ItemService(_repositoryMock.Object);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsMappedItems()
        {
            // Arrange
            var items = new List<Item>
            {
                new Item { Id = 1, Code = "LOU-001", Name = "Prato Raso", Category = "Louças", TotalStock = 100, RentedQuantity = 20, DailyRate = 3.50m },
                new Item { Id = 2, Code = "TAC-001", Name = "Taça Vinho", Category = "Taças", TotalStock = 80, RentedQuantity = 0, DailyRate = 4.00m }
            };

            _repositoryMock.Setup(r => r.GetAllAsync(null, null)).ReturnsAsync(items);

            // Act
            var result = await _itemService.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            var first = result.First();
            Assert.Equal(1, first.Id);
            Assert.Equal(80, first.AvailableQuantity); // 100 - 20
        }

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsItem()
        {
            // Arrange
            var item = new Item { Id = 10, Code = "MES-001", Name = "Mesa Redonda", Category = "Mobiliário", TotalStock = 15, RentedQuantity = 5, DailyRate = 25.00m };
            _repositoryMock.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(item);

            // Act
            var result = await _itemService.GetByIdAsync(10);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(10, result.Id);
            Assert.Equal("MES-001", result.Code);
            Assert.Equal(10, result.AvailableQuantity);
        }

        [Fact]
        public async Task GetByIdAsync_NonExistingId_ThrowsNotFoundException()
        {
            // Arrange
            _repositoryMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Item?)null);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<NotFoundException>(() => _itemService.GetByIdAsync(999));
            Assert.Contains("999", ex.Message);
        }

        [Fact]
        public async Task CreateAsync_ValidDto_AddsAndReturnsItem()
        {
            // Arrange
            var dto = new ItemCreateDto
            {
                Code = "LOU-002",
                Name = "Prato Fundo",
                Category = "Louças",
                TotalStock = 150,
                DailyRate = 3.20m,
                Description = "Prato de porcelana funda"
            };

            _repositoryMock.Setup(r => r.ExistsCodeAsync("LOU-002", null)).ReturnsAsync(false);
            _repositoryMock.Setup(r => r.AddAsync(It.IsAny<Item>()))
                .ReturnsAsync((Item i) =>
                {
                    i.Id = 1;
                    return i;
                });

            // Act
            var result = await _itemService.CreateAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("LOU-002", result.Code);
            Assert.Equal(150, result.AvailableQuantity);
            _repositoryMock.Verify(r => r.AddAsync(It.Is<Item>(i => i.Code == "LOU-002")), Times.Once);
        }

        [Fact]
        public async Task CreateAsync_DuplicateCode_ThrowsConflictException()
        {
            // Arrange
            var dto = new ItemCreateDto
            {
                Code = "LOU-001",
                Name = "Prato Raso",
                Category = "Louças",
                TotalStock = 50,
                DailyRate = 2.50m
            };

            _repositoryMock.Setup(r => r.ExistsCodeAsync("LOU-001", null)).ReturnsAsync(true);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<ConflictException>(() => _itemService.CreateAsync(dto));
            Assert.Contains("LOU-001", ex.Message);
            _repositoryMock.Verify(r => r.AddAsync(It.IsAny<Item>()), Times.Never);
        }

        [Fact]
        public async Task CreateAsync_InvalidValues_ThrowsValidationException()
        {
            // Arrange - Estoque negativo
            var dto = new ItemCreateDto
            {
                Code = "COD-001",
                Name = "Item",
                Category = "Cat",
                TotalStock = -10,
                DailyRate = 5.0m
            };

            // Act & Assert
            await Assert.ThrowsAsync<ValidationException>(() => _itemService.CreateAsync(dto));
        }

        [Fact]
        public async Task UpdateAsync_ValidDto_UpdatesItem()
        {
            // Arrange
            var existingItem = new Item
            {
                Id = 5,
                Code = "TAL-001",
                Name = "Garfo Antigo",
                Category = "Talheres",
                TotalStock = 100,
                RentedQuantity = 20,
                DailyRate = 1.0m
            };

            var updateDto = new ItemUpdateDto
            {
                Code = "TAL-001",
                Name = "Garfo de Mesa Inox",
                Category = "Talheres",
                TotalStock = 120,
                RentedQuantity = 20,
                DailyRate = 1.20m
            };

            _repositoryMock.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(existingItem);
            _repositoryMock.Setup(r => r.ExistsCodeAsync("TAL-001", 5)).ReturnsAsync(false);

            // Act
            var result = await _itemService.UpdateAsync(5, updateDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Garfo de Mesa Inox", result.Name);
            Assert.Equal(120, result.TotalStock);
            Assert.Equal(100, result.AvailableQuantity); // 120 - 20
            _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Item>()), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_AlugadoMaiorQueEstoque_ThrowsValidationException()
        {
            // Arrange
            var existingItem = new Item { Id = 5, Code = "TAL-001", TotalStock = 50, RentedQuantity = 10 };
            var updateDto = new ItemUpdateDto
            {
                Code = "TAL-001",
                Name = "Garfo",
                Category = "Talheres",
                TotalStock = 15,
                RentedQuantity = 20,
                DailyRate = 1.0m
            };

            _repositoryMock.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(existingItem);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<ValidationException>(() => _itemService.UpdateAsync(5, updateDto));
            Assert.Contains("superior ao estoque", ex.Message);
        }

        [Fact]
        public async Task DeleteAsync_ExistingItemWithoutRentals_DeletesItem()
        {
            // Arrange
            var item = new Item { Id = 3, Code = "TOA-001", Name = "Toalha Branca", TotalStock = 20, RentedQuantity = 0 };
            _repositoryMock.Setup(r => r.GetByIdAsync(3)).ReturnsAsync(item);

            // Act
            await _itemService.DeleteAsync(3);

            // Assert
            _repositoryMock.Verify(r => r.DeleteAsync(item), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ItemWithActiveRentals_ThrowsConflictException()
        {
            // Arrange
            var item = new Item { Id = 3, Code = "TOA-001", Name = "Toalha Branca", TotalStock = 20, RentedQuantity = 5 };
            _repositoryMock.Setup(r => r.GetByIdAsync(3)).ReturnsAsync(item);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<ConflictException>(() => _itemService.DeleteAsync(3));
            Assert.Contains("alugadas", ex.Message);
            _repositoryMock.Verify(r => r.DeleteAsync(It.IsAny<Item>()), Times.Never);
        }

        [Fact]
        public async Task CreateAsync_WhenCodeIsEmpty_GeneratesCodeAutomatically()
        {
            // Arrange
            var dto = new ItemCreateDto
            {
                Code = "",
                Name = "Nova Taça",
                Category = "Taças & Copos",
                TotalStock = 50,
                DailyRate = 5.0m
            };

            _repositoryMock.Setup(r => r.GetCodesByPrefixAsync("TAC"))
                .ReturnsAsync(new[] { "TAC-001" });
            _repositoryMock.Setup(r => r.ExistsCodeAsync("TAC-002", null))
                .ReturnsAsync(false);
            _repositoryMock.Setup(r => r.AddAsync(It.IsAny<Item>()))
                .ReturnsAsync(new Item { Id = 10, Code = "TAC-002" });

            // Act
            var result = await _itemService.CreateAsync(dto);

            // Assert
            Assert.Equal("TAC-002", result.Code);
            _repositoryMock.Verify(r => r.AddAsync(It.Is<Item>(i => i.Code == "TAC-002")), Times.Once);
        }
    }
}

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
                new Item { Id = 1, Codigo = "LOU-001", Nome = "Prato Raso", Categoria = "Louças", EstoqueTotal = 100, Alugado = 20, ValorDiaria = 3.50m },
                new Item { Id = 2, Codigo = "TAC-001", Nome = "Taça Vinho", Categoria = "Taças", EstoqueTotal = 80, Alugado = 0, ValorDiaria = 4.00m }
            };

            _repositoryMock.Setup(r => r.GetAllAsync(null, null)).ReturnsAsync(items);

            // Act
            var result = await _itemService.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            var first = result.First();
            Assert.Equal(1, first.Id);
            Assert.Equal(80, first.Disponivel); // 100 - 20
        }

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsItem()
        {
            // Arrange
            var item = new Item { Id = 10, Codigo = "MES-001", Nome = "Mesa Redonda", Categoria = "Mobiliário", EstoqueTotal = 15, Alugado = 5, ValorDiaria = 25.00m };
            _repositoryMock.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(item);

            // Act
            var result = await _itemService.GetByIdAsync(10);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(10, result.Id);
            Assert.Equal("MES-001", result.Codigo);
            Assert.Equal(10, result.Disponivel);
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
                Codigo = "LOU-002",
                Nome = "Prato Fundo",
                Categoria = "Louças",
                EstoqueTotal = 150,
                ValorDiaria = 3.20m,
                Descricao = "Prato de porcelana funda"
            };

            _repositoryMock.Setup(r => r.ExistsCodigoAsync("LOU-002", null)).ReturnsAsync(false);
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
            Assert.Equal("LOU-002", result.Codigo);
            Assert.Equal(150, result.Disponivel);
            _repositoryMock.Verify(r => r.AddAsync(It.Is<Item>(i => i.Codigo == "LOU-002")), Times.Once);
        }

        [Fact]
        public async Task CreateAsync_DuplicateCodigo_ThrowsConflictException()
        {
            // Arrange
            var dto = new ItemCreateDto
            {
                Codigo = "LOU-001",
                Nome = "Prato Raso",
                Categoria = "Louças",
                EstoqueTotal = 50,
                ValorDiaria = 2.50m
            };

            _repositoryMock.Setup(r => r.ExistsCodigoAsync("LOU-001", null)).ReturnsAsync(true);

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
                Codigo = "COD-001",
                Nome = "Item",
                Categoria = "Cat",
                EstoqueTotal = -10,
                ValorDiaria = 5.0m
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
                Codigo = "TAL-001",
                Nome = "Garfo Antigo",
                Categoria = "Talheres",
                EstoqueTotal = 100,
                Alugado = 20,
                ValorDiaria = 1.0m
            };

            var updateDto = new ItemUpdateDto
            {
                Codigo = "TAL-001",
                Nome = "Garfo de Mesa Inox",
                Categoria = "Talheres",
                EstoqueTotal = 120,
                Alugado = 20,
                ValorDiaria = 1.20m
            };

            _repositoryMock.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(existingItem);
            _repositoryMock.Setup(r => r.ExistsCodigoAsync("TAL-001", 5)).ReturnsAsync(false);

            // Act
            var result = await _itemService.UpdateAsync(5, updateDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Garfo de Mesa Inox", result.Nome);
            Assert.Equal(120, result.EstoqueTotal);
            Assert.Equal(100, result.Disponivel); // 120 - 20
            _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Item>()), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_AlugadoMaiorQueEstoque_ThrowsValidationException()
        {
            // Arrange
            var existingItem = new Item { Id = 5, Codigo = "TAL-001", EstoqueTotal = 50, Alugado = 10 };
            var updateDto = new ItemUpdateDto
            {
                Codigo = "TAL-001",
                Nome = "Garfo",
                Categoria = "Talheres",
                EstoqueTotal = 15,
                Alugado = 20, // Inválido: Alugado > EstoqueTotal
                ValorDiaria = 1.0m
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
            var item = new Item { Id = 3, Codigo = "TOA-001", Nome = "Toalha Branca", EstoqueTotal = 20, Alugado = 0 };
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
            var item = new Item { Id = 3, Codigo = "TOA-001", Nome = "Toalha Branca", EstoqueTotal = 20, Alugado = 5 };
            _repositoryMock.Setup(r => r.GetByIdAsync(3)).ReturnsAsync(item);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<ConflictException>(() => _itemService.DeleteAsync(3));
            Assert.Contains("alugadas", ex.Message);
            _repositoryMock.Verify(r => r.DeleteAsync(It.IsAny<Item>()), Times.Never);
        }
    }
}

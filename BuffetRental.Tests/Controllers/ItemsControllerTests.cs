using BuffetRental.Controllers;
using BuffetRental.DTOs;
using BuffetRental.Exceptions;
using BuffetRental.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace BuffetRental.Tests.Controllers
{
    public class ItemsControllerTests
    {
        private readonly Mock<IItemService> _serviceMock;
        private readonly ItemsController _controller;

        public ItemsControllerTests()
        {
            _serviceMock = new Mock<IItemService>();
            _controller = new ItemsController(_serviceMock.Object);
        }

        [Fact]
        public async Task GetAll_ReturnsOkWithList()
        {
            // Arrange
            var list = new List<ItemResponseDto>
            {
                new() { Id = 1, Codigo = "LOU-001", Nome = "Prato Raso", Categoria = "Louças", EstoqueTotal = 50, Alugado = 10, ValorDiaria = 3.5m },
                new() { Id = 2, Codigo = "TAC-001", Nome = "Taça", Categoria = "Taças", EstoqueTotal = 30, Alugado = 0, ValorDiaria = 4.0m }
            };
            _serviceMock.Setup(s => s.GetAllAsync(null, null)).ReturnsAsync(list);

            // Act
            var result = await _controller.GetAll(null, null);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var items = Assert.IsAssignableFrom<IEnumerable<ItemResponseDto>>(okResult.Value);
            Assert.Equal(2, items.Count());
        }

        [Fact]
        public async Task GetById_WhenFound_ReturnsOk()
        {
            // Arrange
            var dto = new ItemResponseDto { Id = 1, Codigo = "LOU-001", Nome = "Prato Raso" };
            _serviceMock.Setup(s => s.GetByIdAsync(1)).ReturnsAsync(dto);

            // Act
            var result = await _controller.GetById(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var item = Assert.IsType<ItemResponseDto>(okResult.Value);
            Assert.Equal(1, item.Id);
        }

        [Fact]
        public async Task GetById_WhenNotFound_ReturnsNotFound()
        {
            // Arrange
            _serviceMock.Setup(s => s.GetByIdAsync(99)).ThrowsAsync(new NotFoundException("Item não encontrado."));

            // Act
            var result = await _controller.GetById(99);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_ValidDto_ReturnsCreated()
        {
            // Arrange
            var createDto = new ItemCreateDto
            {
                Codigo = "LOU-001",
                Nome = "Prato",
                Categoria = "Louças",
                EstoqueTotal = 100,
                ValorDiaria = 2.5m
            };
            var responseDto = new ItemResponseDto { Id = 10, Codigo = "LOU-001", Nome = "Prato" };
            _serviceMock.Setup(s => s.CreateAsync(createDto)).ReturnsAsync(responseDto);

            // Act
            var result = await _controller.Create(createDto);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(StatusCodes.Status201Created, createdResult.StatusCode);
            Assert.Equal(10, ((ItemResponseDto)createdResult.Value!).Id);
        }

        [Fact]
        public async Task Create_DuplicateCodigo_ReturnsConflict()
        {
            // Arrange
            var createDto = new ItemCreateDto { Codigo = "LOU-001", Nome = "Prato", Categoria = "Louças", EstoqueTotal = 10, ValorDiaria = 2m };
            _serviceMock.Setup(s => s.CreateAsync(createDto)).ThrowsAsync(new ConflictException("Código já cadastrado."));

            // Act
            var result = await _controller.Create(createDto);

            // Assert
            var conflictResult = Assert.IsType<ConflictObjectResult>(result);
            Assert.Equal(StatusCodes.Status409Conflict, conflictResult.StatusCode);
        }

        [Fact]
        public async Task Update_ValidDto_ReturnsOk()
        {
            // Arrange
            var updateDto = new ItemUpdateDto { Codigo = "LOU-001", Nome = "Prato Novo", Categoria = "Louças", EstoqueTotal = 50, ValorDiaria = 3m };
            var responseDto = new ItemResponseDto { Id = 1, Codigo = "LOU-001", Nome = "Prato Novo" };
            _serviceMock.Setup(s => s.UpdateAsync(1, updateDto)).ReturnsAsync(responseDto);

            // Act
            var result = await _controller.Update(1, updateDto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(1, ((ItemResponseDto)okResult.Value!).Id);
        }

        [Fact]
        public async Task Delete_WhenSuccessful_ReturnsNoContent()
        {
            // Arrange
            _serviceMock.Setup(s => s.DeleteAsync(1)).Returns(Task.CompletedTask);

            // Act
            var result = await _controller.Delete(1);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Delete_WhenHasRentals_ReturnsConflict()
        {
            // Arrange
            _serviceMock.Setup(s => s.DeleteAsync(1)).ThrowsAsync(new ConflictException("Item alugado."));

            // Act
            var result = await _controller.Delete(1);

            // Assert
            Assert.IsType<ConflictObjectResult>(result);
        }
    }
}

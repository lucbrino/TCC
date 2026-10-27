using BuffetRental.Controllers;
using BuffetRental.DTOs;
using BuffetRental.Exceptions;
using BuffetRental.Services.Interfaces;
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
                new() { Id = 1, Code = "LOU-001", Name = "Prato Raso", Category = "Louças", TotalStock = 50, RentedQuantity = 10, DailyRate = 3.5m },
                new() { Id = 2, Code = "TAC-001", Name = "Taça", Category = "Taças", TotalStock = 30, RentedQuantity = 0, DailyRate = 4.0m }
            };
            _serviceMock.Setup(s => s.GetAllAsync(null, null)).ReturnsAsync(list);

            // Act
            var result = await _controller.GetAll(null, null);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var items = Assert.IsType<IEnumerable<ItemResponseDto>>(okResult.Value, exactMatch: false);
            Assert.Equal(2, items.Count());
        }

        [Fact]
        public async Task GetById_WhenFound_ReturnsOk()
        {
            // Arrange
            var dto = new ItemResponseDto { Id = 1, Code = "LOU-001", Name = "Prato Raso" };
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
            _serviceMock.Setup(s => s.GetByIdAsync(999)).ThrowsAsync(new NotFoundException("Item não encontrado."));

            // Act
            var result = await _controller.GetById(999);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_WhenValid_ReturnsCreatedAtAction()
        {
            // Arrange
            var dto = new ItemCreateDto
            {
                Code = "LOU-001",
                Name = "Prato Raso",
                Category = "Louças",
                TotalStock = 100,
                DailyRate = 2.5m
            };
            var response = new ItemResponseDto
            {
                Id = 1,
                Code = "LOU-001",
                Name = "Prato Raso",
                Category = "Louças",
                TotalStock = 100,
                DailyRate = 2.5m
            };
            _serviceMock.Setup(s => s.CreateAsync(dto)).ReturnsAsync(response);

            // Act
            var result = await _controller.Create(dto);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(1L, createdResult.RouteValues!["id"]);
            Assert.Equal(response, createdResult.Value);
        }

        [Fact]
        public async Task Create_WhenInvalidModel_ReturnsBadRequest()
        {
            // Arrange
            _controller.ModelState.AddModelError("Code", "Código é obrigatório.");
            var dto = new ItemCreateDto();

            // Act
            var result = await _controller.Create(dto);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task Create_WhenConflict_ReturnsConflict()
        {
            // Arrange
            var dto = new ItemCreateDto { Code = "LOU-001", Name = "Prato", Category = "Louças", TotalStock = 10, DailyRate = 1.0m };
            _serviceMock.Setup(s => s.CreateAsync(dto)).ThrowsAsync(new ConflictException("Código duplicado."));

            // Act
            var result = await _controller.Create(dto);

            // Assert
            Assert.IsType<ConflictObjectResult>(result);
        }

        [Fact]
        public async Task Update_WhenValid_ReturnsOk()
        {
            // Arrange
            var dto = new ItemUpdateDto { Code = "LOU-001", Name = "Prato Atualizado", Category = "Louças", TotalStock = 120, DailyRate = 3.0m };
            var response = new ItemResponseDto { Id = 1, Code = "LOU-001", Name = "Prato Atualizado" };
            _serviceMock.Setup(s => s.UpdateAsync(1, dto)).ReturnsAsync(response);

            // Act
            var result = await _controller.Update(1, dto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(response, okResult.Value);
        }

        [Fact]
        public async Task Update_WhenNotFound_ReturnsNotFound()
        {
            // Arrange
            var dto = new ItemUpdateDto { Code = "LOU-001", Name = "Prato", Category = "Louças", TotalStock = 10, DailyRate = 1.0m };
            _serviceMock.Setup(s => s.UpdateAsync(999, dto)).ThrowsAsync(new NotFoundException("Item não encontrado."));

            // Act
            var result = await _controller.Update(999, dto);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Delete_WhenSuccess_ReturnsNoContent()
        {
            // Arrange
            _serviceMock.Setup(s => s.DeleteAsync(1)).Returns(Task.CompletedTask);

            // Act
            var result = await _controller.Delete(1);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Delete_WhenNotFound_ReturnsNotFound()
        {
            // Arrange
            _serviceMock.Setup(s => s.DeleteAsync(999)).ThrowsAsync(new NotFoundException("Item não encontrado."));

            // Act
            var result = await _controller.Delete(999);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Delete_WhenConflict_ReturnsConflict()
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

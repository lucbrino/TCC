using BuffetRental.Controllers;
using BuffetRental.DTOs;
using BuffetRental.Exceptions;
using BuffetRental.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace BuffetRental.Tests.Controllers
{
    public class ClientesControllerTests
    {
        private readonly Mock<IClienteService> _serviceMock;
        private readonly ClientesController _controller;

        public ClientesControllerTests()
        {
            _serviceMock = new Mock<IClienteService>();
            _controller = new ClientesController(_serviceMock.Object);
        }

        [Fact]
        public async Task GetAll_ReturnsOkWithList()
        {
            // Arrange
            var list = new List<ClienteResponseDto>
            {
                new() { Id = 1, Nome = "Cliente 1" },
                new() { Id = 2, Nome = "Cliente 2" }
            };
            _serviceMock.Setup(s => s.GetAllAsync(null))
                .ReturnsAsync(list);

            // Act
            var result = await _controller.GetAll(null);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var items = Assert.IsAssignableFrom<IEnumerable<ClienteResponseDto>>(okResult.Value);
            Assert.Equal(2, items.Count());
        }

        [Fact]
        public async Task GetById_WhenFound_ReturnsOk()
        {
            // Arrange
            var dto = new ClienteResponseDto { Id = 10, Nome = "Ana" };
            _serviceMock.Setup(s => s.GetByIdAsync(10))
                .ReturnsAsync(dto);

            // Act
            var result = await _controller.GetById(10);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var item = Assert.IsType<ClienteResponseDto>(okResult.Value);
            Assert.Equal(10, item.Id);
        }

        [Fact]
        public async Task GetById_WhenNotFound_ReturnsNotFound()
        {
            // Arrange
            _serviceMock.Setup(s => s.GetByIdAsync(99))
                .ThrowsAsync(new NotFoundException("Cliente não encontrado."));

            // Act
            var result = await _controller.GetById(99);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_WhenValid_ReturnsCreatedAtAction()
        {
            // Arrange
            var createDto = new ClienteCreateDto { Nome = "Carlos", Celular = "11999998888", Email = "carlos@a.com", Cpf = "12345678901" };
            var responseDto = new ClienteResponseDto { Id = 5, Nome = "Carlos" };
            _serviceMock.Setup(s => s.CreateAsync(createDto))
                .ReturnsAsync(responseDto);

            // Act
            var result = await _controller.Create(createDto);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(5L, createdResult.RouteValues?["id"]);
        }

        [Fact]
        public async Task Create_WhenDuplicateDocument_ReturnsConflict()
        {
            // Arrange
            var createDto = new ClienteCreateDto { Nome = "Carlos", Celular = "11999998888", Email = "carlos@a.com", Cpf = "12345678901" };
            _serviceMock.Setup(s => s.CreateAsync(createDto))
                .ThrowsAsync(new ConflictException("CPF já cadastrado."));

            // Act
            var result = await _controller.Create(createDto);

            // Assert
            Assert.IsType<ConflictObjectResult>(result);
        }

        [Fact]
        public async Task Create_WhenValidationFails_ReturnsBadRequest()
        {
            // Arrange
            var createDto = new ClienteCreateDto();
            _serviceMock.Setup(s => s.CreateAsync(createDto))
                .ThrowsAsync(new ValidationException("Dados inválidos."));

            // Act
            var result = await _controller.Create(createDto);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task Delete_WhenFound_ReturnsNoContent()
        {
            // Arrange
            _serviceMock.Setup(s => s.DeleteAsync(1))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _controller.Delete(1);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Delete_WhenNotFound_ReturnsNotFound()
        {
            // Arrange
            _serviceMock.Setup(s => s.DeleteAsync(99))
                .ThrowsAsync(new NotFoundException("Não encontrado."));

            // Act
            var result = await _controller.Delete(99);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }
    }
}

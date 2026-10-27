using BuffetRental.Controllers;
using BuffetRental.DTOs;
using BuffetRental.Exceptions;
using BuffetRental.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace BuffetRental.Tests.Controllers
{
    public class ClientsControllerTests
    {
        private readonly Mock<IClientService> _serviceMock;
        private readonly ClientsController _controller;

        public ClientsControllerTests()
        {
            _serviceMock = new Mock<IClientService>();
            _controller = new ClientsController(_serviceMock.Object);
        }

        [Fact]
        public async Task GetAll_ReturnsOkWithList()
        {
            // Arrange
            var list = new List<ClientResponseDto>
            {
                new() { Id = 1, Name = "Cliente 1" },
                new() { Id = 2, Name = "Cliente 2" }
            };
            _serviceMock.Setup(s => s.GetAllAsync(null))
                .ReturnsAsync(list);

            // Act
            var result = await _controller.GetAll(null);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var items = Assert.IsType<IEnumerable<ClientResponseDto>>(okResult.Value, exactMatch: false);
            Assert.Equal(2, items.Count());
        }

        [Fact]
        public async Task GetById_WhenFound_ReturnsOk()
        {
            // Arrange
            var dto = new ClientResponseDto { Id = 10, Name = "Ana" };
            _serviceMock.Setup(s => s.GetByIdAsync(10))
                .ReturnsAsync(dto);

            // Act
            var result = await _controller.GetById(10);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var item = Assert.IsType<ClientResponseDto>(okResult.Value);
            Assert.Equal(10, item.Id);
        }

        [Fact]
        public async Task GetById_WhenNotFound_ReturnsNotFound()
        {
            // Arrange
            _serviceMock.Setup(s => s.GetByIdAsync(99))
                .ThrowsAsync(new NotFoundException("Não encontrado"));

            // Act
            var result = await _controller.GetById(99);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_WhenValid_ReturnsCreatedAtAction()
        {
            // Arrange
            var dto = new ClientCreateDto { Name = "Lucas", Email = "lucas@email.com", Phone = "11999990000", Cpf = "12345678901" };
            var response = new ClientResponseDto { Id = 5, Name = "Lucas" };

            _serviceMock.Setup(s => s.CreateAsync(dto))
                .ReturnsAsync(response);

            // Act
            var result = await _controller.Create(dto);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(5L, createdResult.RouteValues!["id"]);
            Assert.Equal(response, createdResult.Value);
        }

        [Fact]
        public async Task Create_WhenInvalidModel_ReturnsBadRequest()
        {
            // Arrange
            _controller.ModelState.AddModelError("Name", "Required");
            var dto = new ClientCreateDto();

            // Act
            var result = await _controller.Create(dto);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task Create_WhenConflict_ReturnsConflict()
        {
            // Arrange
            var dto = new ClientCreateDto { Name = "Lucas", Email = "lucas@email.com", Phone = "11999990000", Cpf = "12345678901" };
            _serviceMock.Setup(s => s.CreateAsync(dto))
                .ThrowsAsync(new ConflictException("CPF já existe"));

            // Act
            var result = await _controller.Create(dto);

            // Assert
            Assert.IsType<ConflictObjectResult>(result);
        }

        [Fact]
        public async Task Update_WhenValid_ReturnsOk()
        {
            // Arrange
            var dto = new ClientUpdateDto { Name = "Lucas Atualizado", Email = "lucas@email.com", Phone = "11999990000", Cpf = "12345678901" };
            var response = new ClientResponseDto { Id = 5, Name = "Lucas Atualizado" };

            _serviceMock.Setup(s => s.UpdateAsync(5, dto))
                .ReturnsAsync(response);

            // Act
            var result = await _controller.Update(5, dto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(response, okResult.Value);
        }

        [Fact]
        public async Task Update_WhenNotFound_ReturnsNotFound()
        {
            // Arrange
            var dto = new ClientUpdateDto { Name = "Lucas Atualizado", Email = "lucas@email.com", Phone = "11999990000", Cpf = "12345678901" };
            _serviceMock.Setup(s => s.UpdateAsync(99, dto))
                .ThrowsAsync(new NotFoundException("Não encontrado"));

            // Act
            var result = await _controller.Update(99, dto);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Delete_WhenSuccess_ReturnsNoContent()
        {
            // Arrange
            _serviceMock.Setup(s => s.DeleteAsync(5)).Returns(Task.CompletedTask);

            // Act
            var result = await _controller.Delete(5);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Delete_WhenNotFound_ReturnsNotFound()
        {
            // Arrange
            _serviceMock.Setup(s => s.DeleteAsync(99))
                .ThrowsAsync(new NotFoundException("Não encontrado"));

            // Act
            var result = await _controller.Delete(99);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }
    }
}

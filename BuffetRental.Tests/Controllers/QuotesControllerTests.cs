using BuffetRental.Controllers;
using BuffetRental.DTOs;
using BuffetRental.Exceptions;
using BuffetRental.Models.Enums;
using BuffetRental.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace BuffetRental.Tests.Controllers
{
    public class QuotesControllerTests
    {
        private readonly Mock<IQuoteService> _serviceMock;
        private readonly QuotesController _controller;

        public QuotesControllerTests()
        {
            _serviceMock = new Mock<IQuoteService>();
            _controller = new QuotesController(_serviceMock.Object);
        }

        [Fact]
        public async Task GetAll_ReturnsOkWithList()
        {
            // Arrange
            var list = new List<QuoteResponseDto>
            {
                new() { Id = 1, Numero = "ORC-001", ClienteNome = "Cliente A", ValorTotal = 150m, Status = QuoteStatus.Pending },
                new() { Id = 2, Numero = "ORC-002", ClienteNome = "Cliente B", ValorTotal = 250m, Status = QuoteStatus.Approved }
            };
            _serviceMock.Setup(s => s.GetAllAsync(null, null)).ReturnsAsync(list);

            // Act
            var result = await _controller.GetAll(null, null);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var quotes = Assert.IsAssignableFrom<IEnumerable<QuoteResponseDto>>(okResult.Value);
            Assert.Equal(2, quotes.Count());
        }

        [Fact]
        public async Task GetById_WhenFound_ReturnsOk()
        {
            // Arrange
            var dto = new QuoteResponseDto { Id = 1, Numero = "ORC-001", ValorTotal = 200m };
            _serviceMock.Setup(s => s.GetByIdAsync(1)).ReturnsAsync(dto);

            // Act
            var result = await _controller.GetById(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var quote = Assert.IsType<QuoteResponseDto>(okResult.Value);
            Assert.Equal(1, quote.Id);
        }

        [Fact]
        public async Task GetById_WhenNotFound_ReturnsNotFound()
        {
            // Arrange
            _serviceMock.Setup(s => s.GetByIdAsync(999)).ThrowsAsync(new NotFoundException("Orçamento não encontrado."));

            // Act
            var result = await _controller.GetById(999);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Create_WhenValid_ReturnsCreatedAtAction()
        {
            // Arrange
            var dto = new QuoteCreateDto
            {
                ClienteId = 1,
                DataInicio = new DateOnly(2026, 11, 1),
                DataFim = new DateOnly(2026, 11, 2),
                Itens = new List<QuoteItemRequestDto> { new() { ItemId = 1, Quantidade = 10 } }
            };
            var created = new QuoteResponseDto { Id = 5, Numero = "ORC-005", ValorTotal = 100m };
            _serviceMock.Setup(s => s.CreateAsync(dto)).ReturnsAsync(created);

            // Act
            var result = await _controller.Create(dto);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(5L, createdResult.RouteValues?["id"]);
            var res = Assert.IsType<QuoteResponseDto>(createdResult.Value);
            Assert.Equal("ORC-005", res.Numero);
        }

        [Fact]
        public async Task Create_WhenValidationException_ReturnsBadRequest()
        {
            // Arrange
            var dto = new QuoteCreateDto { ClienteId = 1 };
            _serviceMock.Setup(s => s.CreateAsync(dto)).ThrowsAsync(new ValidationException("Data inválida"));

            // Act
            var result = await _controller.Create(dto);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task Approve_WhenSuccessful_ReturnsOk()
        {
            // Arrange
            var approved = new QuoteResponseDto { Id = 1, Numero = "ORC-001", Status = QuoteStatus.Approved };
            _serviceMock.Setup(s => s.ApproveAsync(1)).ReturnsAsync(approved);

            // Act
            var result = await _controller.Approve(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var res = Assert.IsType<QuoteResponseDto>(okResult.Value);
            Assert.Equal(QuoteStatus.Approved, res.Status);
        }

        [Fact]
        public async Task Approve_WhenStockConflict_ReturnsConflict()
        {
            // Arrange
            _serviceMock.Setup(s => s.ApproveAsync(1)).ThrowsAsync(new ConflictException("Estoque insuficiente"));

            // Act
            var result = await _controller.Approve(1);

            // Assert
            Assert.IsType<ConflictObjectResult>(result);
        }

        [Fact]
        public async Task Reject_WhenSuccessful_ReturnsOk()
        {
            // Arrange
            var rejected = new QuoteResponseDto { Id = 1, Numero = "ORC-001", Status = QuoteStatus.Rejected };
            _serviceMock.Setup(s => s.RejectAsync(1)).ReturnsAsync(rejected);

            // Act
            var result = await _controller.Reject(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var res = Assert.IsType<QuoteResponseDto>(okResult.Value);
            Assert.Equal(QuoteStatus.Rejected, res.Status);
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
    }
}

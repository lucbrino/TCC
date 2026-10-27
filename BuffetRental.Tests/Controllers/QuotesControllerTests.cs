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
                new() { Id = 1, Number = "ORC-001", ClientName = "Cliente A", TotalAmount = 150m, Status = QuoteStatus.Pending },
                new() { Id = 2, Number = "ORC-002", ClientName = "Cliente B", TotalAmount = 250m, Status = QuoteStatus.Approved }
            };
            _serviceMock.Setup(s => s.GetAllAsync(null, null)).ReturnsAsync(list);

            // Act
            var result = await _controller.GetAll(null, null);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var quotes = Assert.IsType<IEnumerable<QuoteResponseDto>>(okResult.Value, exactMatch: false);
            Assert.Equal(2, quotes.Count());
        }

        [Fact]
        public async Task GetById_WhenFound_ReturnsOk()
        {
            // Arrange
            var dto = new QuoteResponseDto { Id = 1, Number = "ORC-001", TotalAmount = 200m };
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
                ClientId = 1,
                StartDate = DateOnly.FromDateTime(DateTime.Today.AddDays(5)),
                EndDate = DateOnly.FromDateTime(DateTime.Today.AddDays(7)),
                Items = new List<QuoteItemRequestDto> { new() { ItemId = 1, Quantity = 10 } }
            };
            var response = new QuoteResponseDto { Id = 1, Number = "ORC-001", TotalAmount = 300m };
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
            _controller.ModelState.AddModelError("ClientId", "Required");
            var dto = new QuoteCreateDto();

            // Act
            var result = await _controller.Create(dto);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task Update_WhenValid_ReturnsOk()
        {
            // Arrange
            var dto = new QuoteUpdateDto
            {
                ClientId = 1,
                StartDate = DateOnly.FromDateTime(DateTime.Today.AddDays(5)),
                EndDate = DateOnly.FromDateTime(DateTime.Today.AddDays(7)),
                Items = new List<QuoteItemRequestDto> { new() { ItemId = 1, Quantity = 20 } }
            };
            var response = new QuoteResponseDto { Id = 1, Number = "ORC-001", TotalAmount = 600m };
            _serviceMock.Setup(s => s.UpdateAsync(1, dto)).ReturnsAsync(response);

            // Act
            var result = await _controller.Update(1, dto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(response, okResult.Value);
        }

        [Fact]
        public async Task Approve_WhenValid_ReturnsOk()
        {
            // Arrange
            var response = new QuoteResponseDto { Id = 1, Status = QuoteStatus.Approved };
            _serviceMock.Setup(s => s.ApproveAsync(1)).ReturnsAsync(response);

            // Act
            var result = await _controller.Approve(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(response, okResult.Value);
        }

        [Fact]
        public async Task Reject_WhenValid_ReturnsOk()
        {
            // Arrange
            var response = new QuoteResponseDto { Id = 1, Status = QuoteStatus.Rejected };
            _serviceMock.Setup(s => s.RejectAsync(1)).ReturnsAsync(response);

            // Act
            var result = await _controller.Reject(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(response, okResult.Value);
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
        public async Task Delete_WhenConflict_ReturnsConflict()
        {
            // Arrange
            _serviceMock.Setup(s => s.DeleteAsync(1)).ThrowsAsync(new ConflictException("Não é possível excluir."));

            // Act
            var result = await _controller.Delete(1);

            // Assert
            Assert.IsType<ConflictObjectResult>(result);
        }
    }
}

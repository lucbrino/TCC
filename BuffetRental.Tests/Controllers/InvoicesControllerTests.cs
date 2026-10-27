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
    public class InvoicesControllerTests
    {
        private readonly Mock<IInvoiceService> _serviceMock;
        private readonly InvoicesController _controller;

        public InvoicesControllerTests()
        {
            _serviceMock = new Mock<IInvoiceService>();
            _controller = new InvoicesController(_serviceMock.Object);
        }

        [Fact]
        public async Task GetAll_ReturnsOkWithList()
        {
            // Arrange
            var list = new List<InvoiceResponseDto>
            {
                new() { Id = 1, Number = "FAT-001", TotalAmount = 150m, Status = InvoiceStatus.Open },
                new() { Id = 2, Number = "FAT-002", TotalAmount = 250m, Status = InvoiceStatus.Paid }
            };
            _serviceMock.Setup(s => s.GetAllAsync(null, null)).ReturnsAsync(list);

            // Act
            var result = await _controller.GetAll(null, null);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var items = Assert.IsType<IEnumerable<InvoiceResponseDto>>(okResult.Value, exactMatch: false);
            Assert.Equal(2, items.Count());
        }

        [Fact]
        public async Task GetById_WhenFound_ReturnsOk()
        {
            // Arrange
            var dto = new InvoiceResponseDto { Id = 1, Number = "FAT-001" };
            _serviceMock.Setup(s => s.GetByIdAsync(1)).ReturnsAsync(dto);

            // Act
            var result = await _controller.GetById(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var item = Assert.IsType<InvoiceResponseDto>(okResult.Value);
            Assert.Equal(1, item.Id);
        }

        [Fact]
        public async Task GetById_WhenNotFound_ReturnsNotFound()
        {
            // Arrange
            _serviceMock.Setup(s => s.GetByIdAsync(999)).ThrowsAsync(new NotFoundException("Fatura não encontrada."));

            // Act
            var result = await _controller.GetById(999);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GenerateFromQuote_WhenValid_ReturnsCreatedAtAction()
        {
            // Arrange
            var dto = new InvoiceGenerateRequestDto { Notes = "Ok" };
            var response = new InvoiceResponseDto { Id = 10, Number = "FAT-001" };

            _serviceMock.Setup(s => s.GenerateFromQuoteAsync(1, dto)).ReturnsAsync(response);

            // Act
            var result = await _controller.GenerateFromQuote(1, dto);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(10L, createdResult.RouteValues!["id"]);
            Assert.Equal(response, createdResult.Value);
        }

        [Fact]
        public async Task GenerateFromQuote_WhenQuoteNotFound_ReturnsNotFound()
        {
            // Arrange
            _serviceMock.Setup(s => s.GenerateFromQuoteAsync(999, null))
                .ThrowsAsync(new NotFoundException("Orçamento não encontrado."));

            // Act
            var result = await _controller.GenerateFromQuote(999, null);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GenerateFromQuote_WhenConflict_ReturnsConflict()
        {
            // Arrange
            _serviceMock.Setup(s => s.GenerateFromQuoteAsync(1, null))
                .ThrowsAsync(new ConflictException("Fatura já gerada."));

            // Act
            var result = await _controller.GenerateFromQuote(1, null);

            // Assert
            Assert.IsType<ConflictObjectResult>(result);
        }

        [Fact]
        public async Task MarkAsPaid_WhenValid_ReturnsOk()
        {
            // Arrange
            var response = new InvoiceResponseDto { Id = 1, Status = InvoiceStatus.Paid };
            _serviceMock.Setup(s => s.MarkAsPaidAsync(1)).ReturnsAsync(response);

            // Act
            var result = await _controller.MarkAsPaid(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(response, okResult.Value);
        }

        [Fact]
        public async Task Cancel_WhenValid_ReturnsOk()
        {
            // Arrange
            var response = new InvoiceResponseDto { Id = 1, Status = InvoiceStatus.Cancelled };
            _serviceMock.Setup(s => s.CancelAsync(1)).ReturnsAsync(response);

            // Act
            var result = await _controller.Cancel(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(response, okResult.Value);
        }
    }
}

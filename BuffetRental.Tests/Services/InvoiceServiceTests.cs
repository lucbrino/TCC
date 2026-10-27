using BuffetRental.DTOs;
using BuffetRental.Exceptions;
using BuffetRental.Models.Entities;
using BuffetRental.Models.Enums;
using BuffetRental.Repositories.Interfaces;
using BuffetRental.Services;
using Moq;
using Xunit;

namespace BuffetRental.Tests.Services
{
    public class InvoiceServiceTests
    {
        private readonly Mock<IInvoiceRepository> _invoiceRepoMock;
        private readonly Mock<IQuoteRepository> _quoteRepoMock;
        private readonly InvoiceService _service;

        public InvoiceServiceTests()
        {
            _invoiceRepoMock = new Mock<IInvoiceRepository>();
            _quoteRepoMock = new Mock<IQuoteRepository>();
            _service = new InvoiceService(_invoiceRepoMock.Object, _quoteRepoMock.Object);
        }

        [Fact]
        public async Task GenerateFromQuoteAsync_WhenQuoteNotFound_ThrowsNotFoundException()
        {
            // Arrange
            _quoteRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Quote?)null);

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(() => _service.GenerateFromQuoteAsync(99));
        }

        [Fact]
        public async Task GenerateFromQuoteAsync_WhenQuoteNotApproved_ThrowsValidationException()
        {
            // Arrange
            var quote = new Quote { Id = 1, Status = QuoteStatus.Pending };
            _quoteRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(quote);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<ValidationException>(() => _service.GenerateFromQuoteAsync(1));
            Assert.Contains("aprovados", ex.Message);
        }

        [Fact]
        public async Task GenerateFromQuoteAsync_WhenActiveInvoiceAlreadyExists_ThrowsConflictException()
        {
            // Arrange
            var quote = new Quote { Id = 1, Number = "ORC-001", Status = QuoteStatus.Approved };
            var existingInvoice = new Invoice { Id = 10, Number = "FAT-001", Status = InvoiceStatus.Open };

            _quoteRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(quote);
            _invoiceRepoMock.Setup(r => r.GetByQuoteIdAsync(1)).ReturnsAsync(existingInvoice);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<ConflictException>(() => _service.GenerateFromQuoteAsync(1));
            Assert.Contains("já possui uma fatura", ex.Message);
        }

        [Fact]
        public async Task GenerateFromQuoteAsync_WhenValid_CreatesInvoiceAndMarksQuoteAsInvoiced()
        {
            // Arrange
            var client = new Client { Id = 1, Name = "Cliente Teste" };
            var quote = new Quote
            {
                Id = 1,
                Number = "ORC-2026-001",
                ClientId = 1,
                Client = client,
                TotalAmount = 500m,
                Status = QuoteStatus.Approved,
                StartDate = DateOnly.FromDateTime(DateTime.Today.AddDays(5))
            };

            _quoteRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(quote);
            _invoiceRepoMock.Setup(r => r.GetByQuoteIdAsync(1)).ReturnsAsync((Invoice?)null);
            _invoiceRepoMock.Setup(r => r.GenerateNextNumberAsync()).ReturnsAsync("FAT-2026-001");
            _invoiceRepoMock.Setup(r => r.AddAsync(It.IsAny<Invoice>()))
                .ReturnsAsync((Invoice inv) =>
                {
                    inv.Id = 10;
                    return inv;
                });

            // Act
            var result = await _service.GenerateFromQuoteAsync(1, new InvoiceGenerateRequestDto
            {
                DueDate = DateOnly.FromDateTime(DateTime.Today.AddDays(7)),
                Notes = "Faturado com sucesso"
            });

            // Assert
            Assert.NotNull(result);
            Assert.Equal("FAT-2026-001", result.Number);
            Assert.Equal(500m, result.TotalAmount);
            Assert.Equal(InvoiceStatus.Open, result.Status);
            Assert.Equal("Aberta", result.StatusDescription);
            Assert.Equal("Cliente Teste", result.ClientName);
            Assert.Equal(QuoteStatus.Invoiced, quote.Status);

            _quoteRepoMock.Verify(r => r.UpdateAsync(quote), Times.Once);
            _invoiceRepoMock.Verify(r => r.AddAsync(It.IsAny<Invoice>()), Times.Once);
        }

        [Fact]
        public async Task MarkAsPaidAsync_WhenNotFound_ThrowsNotFoundException()
        {
            // Arrange
            _invoiceRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Invoice?)null);

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(() => _service.MarkAsPaidAsync(99));
        }

        [Fact]
        public async Task MarkAsPaidAsync_WhenAlreadyPaid_ThrowsValidationException()
        {
            // Arrange
            var invoice = new Invoice { Id = 1, Status = InvoiceStatus.Paid };
            _invoiceRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(invoice);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<ValidationException>(() => _service.MarkAsPaidAsync(1));
            Assert.Contains("já está paga", ex.Message);
        }

        [Fact]
        public async Task MarkAsPaidAsync_WhenCancelled_ThrowsValidationException()
        {
            // Arrange
            var invoice = new Invoice { Id = 1, Status = InvoiceStatus.Cancelled };
            _invoiceRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(invoice);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<ValidationException>(() => _service.MarkAsPaidAsync(1));
            Assert.Contains("cancelada", ex.Message);
        }

        [Fact]
        public async Task MarkAsPaidAsync_WhenValid_SetsStatusPaidAndPaymentDate()
        {
            // Arrange
            var invoice = new Invoice { Id = 1, Status = InvoiceStatus.Open };
            _invoiceRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(invoice);

            // Act
            var result = await _service.MarkAsPaidAsync(1);

            // Assert
            Assert.Equal(InvoiceStatus.Paid, result.Status);
            Assert.Equal("Paga", result.StatusDescription);
            Assert.NotNull(result.PaidAt);
            _invoiceRepoMock.Verify(r => r.UpdateAsync(invoice), Times.Once);
        }

        [Fact]
        public async Task CancelAsync_WhenPaid_ThrowsConflictException()
        {
            // Arrange
            var invoice = new Invoice { Id = 1, Status = InvoiceStatus.Paid };
            _invoiceRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(invoice);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<ConflictException>(() => _service.CancelAsync(1));
            Assert.Contains("já foi paga", ex.Message);
        }

        [Fact]
        public async Task CancelAsync_WhenOpen_CancelsAndRevertsQuoteToApproved()
        {
            // Arrange
            var quote = new Quote { Id = 5, Status = QuoteStatus.Invoiced };
            var invoice = new Invoice { Id = 1, QuoteId = 5, Quote = quote, Status = InvoiceStatus.Open };

            _invoiceRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(invoice);
            _quoteRepoMock.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(quote);

            // Act
            var result = await _service.CancelAsync(1);

            // Assert
            Assert.Equal(InvoiceStatus.Cancelled, result.Status);
            Assert.Equal(QuoteStatus.Approved, quote.Status);
            _quoteRepoMock.Verify(r => r.UpdateAsync(quote), Times.Once);
            _invoiceRepoMock.Verify(r => r.UpdateAsync(invoice), Times.Once);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsMappedInvoices()
        {
            // Arrange
            var list = new List<Invoice>
            {
                new() { Id = 1, Number = "FAT-001", TotalAmount = 100m, Status = InvoiceStatus.Open },
                new() { Id = 2, Number = "FAT-002", TotalAmount = 200m, Status = InvoiceStatus.Paid }
            };
            _invoiceRepoMock.Setup(r => r.GetAllAsync(null, null)).ReturnsAsync(list);

            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.Equal(2, result.Count());
        }
    }
}

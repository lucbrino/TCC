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
    public class QuoteServiceTests
    {
        private readonly Mock<IQuoteRepository> _quoteRepoMock;
        private readonly Mock<IClientRepository> _clientRepoMock;
        private readonly Mock<IItemRepository> _itemRepoMock;
        private readonly QuoteService _quoteService;

        public QuoteServiceTests()
        {
            _quoteRepoMock = new Mock<IQuoteRepository>();
            _clientRepoMock = new Mock<IClientRepository>();
            _itemRepoMock = new Mock<IItemRepository>();

            _quoteService = new QuoteService(
                _quoteRepoMock.Object,
                _itemRepoMock.Object,
                _clientRepoMock.Object
            );
        }

        [Fact]
        public async Task GetAllAsync_ReturnsMappedQuotes()
        {
            // Arrange
            var quotes = new List<Quote>
            {
                new Quote
                {
                    Id = 1,
                    Number = "ORC-2026-001",
                    ClientId = 1,
                    Client = new Client { Id = 1, Name = "Maria Silva", Email = "maria@test.com", Phone = "1199999999" },
                    EventName = "Casamento",
                    StartDate = new DateOnly(2026, 11, 1),
                    EndDate = new DateOnly(2026, 11, 3),
                    Days = 3,
                    Freight = 100,
                    Discount = 50,
                    TotalAmount = 450,
                    Status = QuoteStatus.Pending,
                    CreatedAt = DateTime.UtcNow
                }
            };

            _quoteRepoMock.Setup(r => r.GetAllAsync(null, null)).ReturnsAsync(quotes);

            // Act
            var result = await _quoteService.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            var list = result.ToList();
            Assert.Single(list);
            Assert.Equal("ORC-2026-001", list[0].Number);
            Assert.Equal("Maria Silva", list[0].ClientName);
        }

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsQuoteWithDetails()
        {
            // Arrange
            var quote = new Quote
            {
                Id = 10,
                Number = "ORC-2026-010",
                ClientId = 2,
                Client = new Client { Id = 2, Name = "Buffet Requinte", Email = "req@test.com", Phone = "1198888888" },
                StartDate = new DateOnly(2026, 12, 1),
                EndDate = new DateOnly(2026, 12, 2),
                Days = 2,
                Freight = 50,
                TotalAmount = 250,
                Status = QuoteStatus.Approved,
                Items = new List<QuoteItem>
                {
                    new QuoteItem
                    {
                        Id = 1,
                        QuoteId = 10,
                        ItemId = 5,
                        Item = new Item { Id = 5, Code = "LOU-001", Name = "Prato Raso", Category = "Louças", DailyRate = 4.00m },
                        Quantity = 50,
                        DailyRate = 4.00m,
                        Subtotal = 200.00m
                    }
                }
            };

            _quoteRepoMock.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(quote);

            // Act
            var result = await _quoteService.GetByIdAsync(10);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(10, result.Id);
            Assert.Equal("Buffet Requinte", result.ClientName);
            Assert.Single(result.Items);
            Assert.Equal(50, result.Items[0].Quantity);
            Assert.Equal(200.00m, result.Items[0].Subtotal);
        }

        [Fact]
        public async Task GetByIdAsync_NonExistingId_ThrowsNotFoundException()
        {
            // Arrange
            _quoteRepoMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Quote?)null);

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(() => _quoteService.GetByIdAsync(999));
        }

        [Fact]
        public async Task CreateAsync_ValidDto_CalculatesDurationSubtotalTotalAndAddsQuote()
        {
            // Arrange
            var dto = new QuoteCreateDto
            {
                ClientId = 1,
                EventName = "Aniversário 50 anos",
                StartDate = new DateOnly(2026, 11, 10),
                EndDate = new DateOnly(2026, 11, 11), // 2 dias
                Freight = 100m,
                Discount = 20m,
                Items = new List<QuoteItemRequestDto>
                {
                    new QuoteItemRequestDto { ItemId = 1, Quantity = 50 }
                }
            };

            var client = new Client { Id = 1, Name = "João Carlos", Email = "joao@test.com", Phone = "11977777777" };
            var item = new Item { Id = 1, Code = "TAC-001", Name = "Taça Cristal", Category = "Taças", TotalStock = 100, RentedQuantity = 0, DailyRate = 5.00m };

            _clientRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(client);
            _itemRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(item);
            _quoteRepoMock.Setup(r => r.GenerateNextNumberAsync()).ReturnsAsync("ORC-2026-001");
            _quoteRepoMock.Setup(r => r.AddAsync(It.IsAny<Quote>()))
                .ReturnsAsync((Quote q) =>
                {
                    q.Id = 100;
                    return q;
                });
            _quoteRepoMock.Setup(r => r.GetByIdAsync(100)).ReturnsAsync((Quote?)null);

            // Act
            var result = await _quoteService.CreateAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(100, result.Id);
            Assert.Equal("ORC-2026-001", result.Number);
            Assert.Equal(2, result.Days);
            // Subtotal: 50 * 5.00 * 2 = 500
            Assert.Equal(500m, result.RentalSubtotal);
            Assert.Equal(100m, result.Freight);
            Assert.Equal(20m, result.Discount);
            // Total: 500 + 100 - 20 = 580
            Assert.Equal(580m, result.TotalAmount);
            Assert.Equal(QuoteStatus.Pending, result.Status);
        }

        [Fact]
        public async Task CreateAsync_EndDateBeforeStartDate_ThrowsValidationException()
        {
            // Arrange
            var dto = new QuoteCreateDto
            {
                ClientId = 1,
                StartDate = new DateOnly(2026, 11, 15),
                EndDate = new DateOnly(2026, 11, 10),
                Items = new List<QuoteItemRequestDto> { new() { ItemId = 1, Quantity = 5 } }
            };

            _clientRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Client { Id = 1 });

            // Act & Assert
            await Assert.ThrowsAsync<ValidationException>(() => _quoteService.CreateAsync(dto));
        }

        [Fact]
        public async Task ApproveAsync_SufficientStock_ReservesStockAndApproves()
        {
            // Arrange
            var item = new Item { Id = 1, TotalStock = 100, RentedQuantity = 20, DailyRate = 10m };
            var quote = new Quote
            {
                Id = 1,
                Status = QuoteStatus.Pending,
                Items = new List<QuoteItem>
                {
                    new() { ItemId = 1, Quantity = 30 }
                }
            };

            _quoteRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(quote);
            _itemRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(item);

            // Act
            var result = await _quoteService.ApproveAsync(1);

            // Assert
            Assert.Equal(QuoteStatus.Approved, result.Status);
            Assert.Equal(50, item.RentedQuantity); // 20 + 30
            _itemRepoMock.Verify(r => r.UpdateAsync(item), Times.Once);
            _quoteRepoMock.Verify(r => r.UpdateAsync(quote), Times.Once);
        }

        [Fact]
        public async Task ApproveAsync_InsufficientStock_ThrowsConflictException()
        {
            // Arrange
            var item = new Item { Id = 1, Name = "Cadeira", TotalStock = 50, RentedQuantity = 40, DailyRate = 5m };
            var quote = new Quote
            {
                Id = 1,
                Status = QuoteStatus.Pending,
                Items = new List<QuoteItem>
                {
                    new() { ItemId = 1, Quantity = 20 } // Disponível: 10
                }
            };

            _quoteRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(quote);
            _itemRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(item);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<ConflictException>(() => _quoteService.ApproveAsync(1));
            Assert.Contains("Estoque insuficiente", ex.Message);
        }

        [Fact]
        public async Task RejectAsync_WhenApproved_ReleasesStockAndRejects()
        {
            // Arrange
            var item = new Item { Id = 1, TotalStock = 100, RentedQuantity = 50, DailyRate = 10m };
            var quote = new Quote
            {
                Id = 1,
                Status = QuoteStatus.Approved,
                Items = new List<QuoteItem>
                {
                    new() { ItemId = 1, Quantity = 30 }
                }
            };

            _quoteRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(quote);
            _itemRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(item);

            // Act
            var result = await _quoteService.RejectAsync(1);

            // Assert
            Assert.Equal(QuoteStatus.Rejected, result.Status);
            Assert.Equal(20, item.RentedQuantity); // 50 - 30
            _itemRepoMock.Verify(r => r.UpdateAsync(item), Times.Once);
            _quoteRepoMock.Verify(r => r.UpdateAsync(quote), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_WhenApproved_ThrowsConflictException()
        {
            // Arrange
            var quote = new Quote { Id = 1, Status = QuoteStatus.Approved };
            _quoteRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(quote);

            // Act & Assert
            await Assert.ThrowsAsync<ConflictException>(() => _quoteService.DeleteAsync(1));
        }
    }
}

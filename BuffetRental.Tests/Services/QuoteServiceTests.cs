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
        private readonly Mock<IClienteRepository> _clienteRepoMock;
        private readonly Mock<IItemRepository> _itemRepoMock;
        private readonly QuoteService _quoteService;

        public QuoteServiceTests()
        {
            _quoteRepoMock = new Mock<IQuoteRepository>();
            _clienteRepoMock = new Mock<IClienteRepository>();
            _itemRepoMock = new Mock<IItemRepository>();

            _quoteService = new QuoteService(
                _quoteRepoMock.Object,
                _clienteRepoMock.Object,
                _itemRepoMock.Object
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
                    Numero = "ORC-2026-001",
                    ClienteId = 1,
                    Cliente = new Cliente { Id = 1, Nome = "Maria Silva", Email = "maria@test.com", Celular = "1199999999" },
                    Evento = "Casamento",
                    DataInicio = new DateOnly(2026, 11, 1),
                    DataFim = new DateOnly(2026, 11, 3),
                    Dias = 2,
                    Frete = 100,
                    Desconto = 50,
                    ValorTotal = 450,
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
            Assert.Equal("ORC-2026-001", list[0].Numero);
            Assert.Equal("Maria Silva", list[0].ClienteNome);
        }

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsQuoteWithDetails()
        {
            // Arrange
            var quote = new Quote
            {
                Id = 10,
                Numero = "ORC-2026-010",
                ClienteId = 2,
                Cliente = new Cliente { Id = 2, Nome = "Buffet Requinte", Email = "req@test.com", Celular = "1198888888" },
                DataInicio = new DateOnly(2026, 12, 1),
                DataFim = new DateOnly(2026, 12, 2),
                Dias = 1,
                Frete = 50,
                ValorTotal = 250,
                Status = QuoteStatus.Approved,
                Itens = new List<QuoteItem>
                {
                    new QuoteItem
                    {
                        Id = 1,
                        QuoteId = 10,
                        ItemId = 5,
                        Item = new Item { Id = 5, Codigo = "LOU-001", Nome = "Prato Raso", Categoria = "Louças", ValorDiaria = 4.00m },
                        Quantidade = 50,
                        ValorDiaria = 4.00m,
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
            Assert.Equal("Buffet Requinte", result.ClienteNome);
            Assert.Single(result.Itens);
            Assert.Equal(50, result.Itens[0].Quantidade);
            Assert.Equal(200.00m, result.Itens[0].Subtotal);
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
                ClienteId = 1,
                Evento = "Aniversário 50 anos",
                DataInicio = new DateOnly(2026, 11, 10),
                DataFim = new DateOnly(2026, 11, 12), // 2 dias
                Frete = 100m,
                Desconto = 20m,
                Itens = new List<QuoteItemRequestDto>
                {
                    new QuoteItemRequestDto { ItemId = 1, Quantidade = 50 }
                }
            };

            var cliente = new Cliente { Id = 1, Nome = "João Carlos", Email = "joao@test.com", Celular = "11977777777" };
            var item = new Item { Id = 1, Codigo = "TAC-001", Nome = "Taça Cristal", Categoria = "Taças", EstoqueTotal = 100, Alugado = 0, ValorDiaria = 5.00m };

            _clienteRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(cliente);
            _itemRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(item);
            _quoteRepoMock.Setup(r => r.GenerateNextNumeroAsync()).ReturnsAsync("ORC-2026-001");
            _quoteRepoMock.Setup(r => r.AddAsync(It.IsAny<Quote>()))
                .ReturnsAsync((Quote q) =>
                {
                    q.Id = 100;
                    return q;
                });

            // Act
            var result = await _quoteService.CreateAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(100, result.Id);
            Assert.Equal("ORC-2026-001", result.Numero);
            Assert.Equal("João Carlos", result.ClienteNome);
            Assert.Equal(2, result.Dias);
            // Subtotal: 50 * 5.00 * 2 = 500
            Assert.Equal(500m, result.SubtotalLocacao);
            Assert.Equal(100m, result.Frete);
            Assert.Equal(20m, result.Desconto);
            // Total: 500 + 100 - 20 = 580
            Assert.Equal(580m, result.ValorTotal);
            Assert.Equal(QuoteStatus.Pending, result.Status);
        }

        [Fact]
        public async Task CreateAsync_EndDateBeforeStartDate_ThrowsValidationException()
        {
            // Arrange
            var dto = new QuoteCreateDto
            {
                ClienteId = 1,
                DataInicio = new DateOnly(2026, 11, 15),
                DataFim = new DateOnly(2026, 11, 10),
                Itens = new List<QuoteItemRequestDto> { new QuoteItemRequestDto { ItemId = 1, Quantidade = 10 } }
            };

            // Act & Assert
            var ex = await Assert.ThrowsAsync<ValidationException>(() => _quoteService.CreateAsync(dto));
            Assert.Contains("devolução", ex.Message, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task CreateAsync_NonExistingClient_ThrowsNotFoundException()
        {
            // Arrange
            var dto = new QuoteCreateDto
            {
                ClienteId = 999,
                DataInicio = new DateOnly(2026, 11, 10),
                DataFim = new DateOnly(2026, 11, 11),
                Itens = new List<QuoteItemRequestDto> { new QuoteItemRequestDto { ItemId = 1, Quantidade = 10 } }
            };

            _clienteRepoMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Cliente?)null);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<NotFoundException>(() => _quoteService.CreateAsync(dto));
            Assert.Contains("999", ex.Message);
        }

        [Fact]
        public async Task ApproveAsync_SufficientStock_SetsStatusApprovedAndIncreasesAlugado()
        {
            // Arrange
            var item = new Item { Id = 1, Codigo = "LOU-001", Nome = "Prato", Categoria = "Louça", EstoqueTotal = 100, Alugado = 20, ValorDiaria = 3m };
            var quote = new Quote
            {
                Id = 1,
                Numero = "ORC-001",
                Status = QuoteStatus.Pending,
                Cliente = new Cliente { Id = 1, Nome = "Cliente Teste", Email = "c@test.com", Celular = "11999999" },
                Itens = new List<QuoteItem>
                {
                    new QuoteItem { ItemId = 1, Quantidade = 30, ValorDiaria = 3m, Subtotal = 90m }
                }
            };

            _quoteRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(quote);
            _itemRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(item);

            // Act
            var result = await _quoteService.ApproveAsync(1);

            // Assert
            Assert.Equal(QuoteStatus.Approved, result.Status);
            Assert.Equal(50, item.Alugado); // 20 + 30
            _itemRepoMock.Verify(r => r.UpdateAsync(item), Times.Once);
            _quoteRepoMock.Verify(r => r.UpdateAsync(quote), Times.Once);
        }

        [Fact]
        public async Task ApproveAsync_InsufficientStock_ThrowsConflictException()
        {
            // Arrange
            var item = new Item { Id = 1, Codigo = "LOU-001", Nome = "Prato", Categoria = "Louça", EstoqueTotal = 50, Alugado = 40, ValorDiaria = 3m };
            var quote = new Quote
            {
                Id = 1,
                Numero = "ORC-001",
                Status = QuoteStatus.Pending,
                Itens = new List<QuoteItem>
                {
                    new QuoteItem { ItemId = 1, Quantidade = 20, ValorDiaria = 3m }
                }
            };

            _quoteRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(quote);
            _itemRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(item);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<ConflictException>(() => _quoteService.ApproveAsync(1));
            Assert.Contains("Estoque insuficiente", ex.Message);
        }

        [Fact]
        public async Task ApproveAsync_AlreadyApproved_ThrowsConflictException()
        {
            // Arrange
            var quote = new Quote
            {
                Id = 1,
                Numero = "ORC-001",
                Status = QuoteStatus.Approved
            };

            _quoteRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(quote);

            // Act & Assert
            await Assert.ThrowsAsync<ConflictException>(() => _quoteService.ApproveAsync(1));
        }

        [Fact]
        public async Task RejectAsync_ReleasesStockIfPreviouslyApproved()
        {
            // Arrange
            var item = new Item { Id = 1, Codigo = "LOU-001", Nome = "Prato", Categoria = "Louça", EstoqueTotal = 100, Alugado = 50, ValorDiaria = 3m };
            var quote = new Quote
            {
                Id = 1,
                Numero = "ORC-001",
                Status = QuoteStatus.Approved,
                Cliente = new Cliente { Id = 1, Nome = "Cliente Teste", Email = "c@test.com", Celular = "11999999" },
                Itens = new List<QuoteItem>
                {
                    new QuoteItem { ItemId = 1, Quantidade = 20, ValorDiaria = 3m }
                }
            };

            _quoteRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(quote);
            _itemRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(item);

            // Act
            var result = await _quoteService.RejectAsync(1);

            // Assert
            Assert.Equal(QuoteStatus.Rejected, result.Status);
            Assert.Equal(30, item.Alugado); // 50 - 20
            _itemRepoMock.Verify(r => r.UpdateAsync(item), Times.Once);
            _quoteRepoMock.Verify(r => r.UpdateAsync(quote), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_InvoicedQuote_ThrowsConflictException()
        {
            // Arrange
            var quote = new Quote
            {
                Id = 1,
                Numero = "ORC-001",
                Status = QuoteStatus.Invoiced
            };

            _quoteRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(quote);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<ConflictException>(() => _quoteService.DeleteAsync(1));
            Assert.Contains("faturado", ex.Message, StringComparison.OrdinalIgnoreCase);
        }
    }
}

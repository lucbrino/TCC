using BuffetRental.DTOs;
using BuffetRental.Exceptions;
using BuffetRental.Models.Entities;
using BuffetRental.Repositories.Interfaces;
using BuffetRental.Services;
using Moq;
using Xunit;

namespace BuffetRental.Tests.Services
{
    public class ClientServiceTests
    {
        private readonly Mock<IClientRepository> _repositoryMock;
        private readonly ClientService _clientService;

        public ClientServiceTests()
        {
            _repositoryMock = new Mock<IClientRepository>();
            _clientService = new ClientService(_repositoryMock.Object);
        }

        [Fact]
        public async Task CreateAsync_WithValidCpf_CreatesAndReturnsClient()
        {
            // Arrange
            var dto = new ClientCreateDto
            {
                Name = "Maria Silva",
                Email = "maria@email.com",
                Phone = "11999998888",
                Cpf = "12345678901",
                BirthDate = new DateOnly(1990, 5, 10),
                Street = "Rua das Flores",
                Number = "123",
                City = "São Paulo",
                State = "SP",
                ZipCode = "01001000"
            };

            _repositoryMock.Setup(r => r.ExistsCpfAsync("12345678901", null))
                .ReturnsAsync(false);

            _repositoryMock.Setup(r => r.AddAsync(It.IsAny<Client>()))
                .ReturnsAsync((Client c) =>
                {
                    c.Id = 1;
                    return c;
                });

            // Act
            var result = await _clientService.CreateAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Maria Silva", result.Name);
            Assert.Equal("12345678901", result.Cpf);
            Assert.Contains("Rua das Flores, 123", result.Address);
            _repositoryMock.Verify(r => r.AddAsync(It.IsAny<Client>()), Times.Once);
        }

        [Fact]
        public async Task CreateAsync_WithValidCnpj_CreatesAndReturnsClient()
        {
            // Arrange
            var dto = new ClientCreateDto
            {
                Name = "Empresa X",
                Email = "contato@empresax.com",
                Phone = "1133334444",
                Cnpj = "12.345.678/0001-90"
            };

            _repositoryMock.Setup(r => r.ExistsCnpjAsync("12345678000190", null))
                .ReturnsAsync(false);

            _repositoryMock.Setup(r => r.AddAsync(It.IsAny<Client>()))
                .ReturnsAsync((Client c) =>
                {
                    c.Id = 2;
                    return c;
                });

            // Act
            var result = await _clientService.CreateAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Id);
            Assert.Equal("12345678000190", result.Cnpj);
        }

        [Fact]
        public async Task CreateAsync_WithoutCpfAndCnpj_ThrowsValidationException()
        {
            // Arrange
            var dto = new ClientCreateDto
            {
                Name = "Sem Documento",
                Email = "semdoc@email.com",
                Phone = "11999998888"
            };

            // Act & Assert
            await Assert.ThrowsAsync<ValidationException>(() => _clientService.CreateAsync(dto));
        }

        [Fact]
        public async Task CreateAsync_WithBothCpfAndCnpj_ThrowsValidationException()
        {
            // Arrange
            var dto = new ClientCreateDto
            {
                Name = "Duplo Documento",
                Email = "duplo@email.com",
                Phone = "11999998888",
                Cpf = "12345678901",
                Cnpj = "12345678000190"
            };

            // Act & Assert
            await Assert.ThrowsAsync<ValidationException>(() => _clientService.CreateAsync(dto));
        }

        [Fact]
        public async Task CreateAsync_WithFutureBirthDate_ThrowsValidationException()
        {
            // Arrange
            var dto = new ClientCreateDto
            {
                Name = "Futuro",
                Email = "futuro@email.com",
                Phone = "11999998888",
                Cpf = "12345678901",
                BirthDate = DateOnly.FromDateTime(DateTime.Today.AddDays(1))
            };

            // Act & Assert
            await Assert.ThrowsAsync<ValidationException>(() => _clientService.CreateAsync(dto));
        }

        [Fact]
        public async Task CreateAsync_WhenCpfAlreadyExists_ThrowsConflictException()
        {
            // Arrange
            var dto = new ClientCreateDto
            {
                Name = "Duplicado",
                Email = "dup@email.com",
                Phone = "11999998888",
                Cpf = "12345678901"
            };

            _repositoryMock.Setup(r => r.ExistsCpfAsync("12345678901", null))
                .ReturnsAsync(true);

            // Act & Assert
            await Assert.ThrowsAsync<ConflictException>(() => _clientService.CreateAsync(dto));
        }

        [Fact]
        public async Task GetByIdAsync_WhenExists_ReturnsDto()
        {
            // Arrange
            var client = new Client { Id = 10, Name = "Lucas", Email = "lucas@email.com", Phone = "11999" };
            _repositoryMock.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(client);

            // Act
            var result = await _clientService.GetByIdAsync(10);

            // Assert
            Assert.Equal(10, result.Id);
            Assert.Equal("Lucas", result.Name);
        }

        [Fact]
        public async Task GetByIdAsync_WhenNotFound_ThrowsNotFoundException()
        {
            // Arrange
            _repositoryMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Client?)null);

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(() => _clientService.GetByIdAsync(99));
        }

        [Fact]
        public async Task UpdateAsync_WhenValid_UpdatesAndReturnsDto()
        {
            // Arrange
            var existing = new Client { Id = 1, Name = "Velho", Email = "v@email.com", Phone = "11", Cpf = "111" };
            var dto = new ClientUpdateDto
            {
                Name = "Novo",
                Email = "n@email.com",
                Phone = "22",
                Cpf = "222"
            };

            _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existing);
            _repositoryMock.Setup(r => r.ExistsCpfAsync("222", 1)).ReturnsAsync(false);

            // Act
            var result = await _clientService.UpdateAsync(1, dto);

            // Assert
            Assert.Equal("Novo", result.Name);
            Assert.Equal("n@email.com", result.Email);
            Assert.Equal("222", result.Cpf);
            _repositoryMock.Verify(r => r.UpdateAsync(existing), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_WhenFound_Deletes()
        {
            // Arrange
            var existing = new Client { Id = 1, Name = "Remover" };
            _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existing);

            // Act
            await _clientService.DeleteAsync(1);

            // Assert
            _repositoryMock.Verify(r => r.DeleteAsync(existing), Times.Once);
        }
    }
}

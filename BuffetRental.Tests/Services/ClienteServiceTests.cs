using BuffetRental.DTOs;
using BuffetRental.Exceptions;
using BuffetRental.Models.Entities;
using BuffetRental.Repositories.Interfaces;
using BuffetRental.Services;
using Moq;
using Xunit;

namespace BuffetRental.Tests.Services
{
    public class ClienteServiceTests
    {
        private readonly Mock<IClienteRepository> _repositoryMock;
        private readonly ClienteService _clienteService;

        public ClienteServiceTests()
        {
            _repositoryMock = new Mock<IClienteRepository>();
            _clienteService = new ClienteService(_repositoryMock.Object);
        }

        [Fact]
        public async Task CreateAsync_WithValidCpf_CreatesAndReturnsCliente()
        {
            // Arrange
            var dto = new ClienteCreateDto
            {
                Nome = "Maria Silva",
                Email = "maria@email.com",
                Celular = "11999998888",
                Cpf = "12345678901",
                DataNascimento = new DateOnly(1990, 5, 10),
                Logradouro = "Rua das Flores",
                Numero = "123",
                Cidade = "São Paulo",
                Estado = "SP",
                Cep = "01001000"
            };

            _repositoryMock.Setup(r => r.ExistsCpfAsync("12345678901", null))
                .ReturnsAsync(false);

            _repositoryMock.Setup(r => r.AddAsync(It.IsAny<Cliente>()))
                .ReturnsAsync((Cliente c) =>
                {
                    c.Id = 1;
                    return c;
                });

            // Act
            var result = await _clienteService.CreateAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Maria Silva", result.Nome);
            Assert.Equal("12345678901", result.Cpf);
            Assert.Contains("Rua das Flores, 123", result.EnderecoCliente);
            _repositoryMock.Verify(r => r.AddAsync(It.IsAny<Cliente>()), Times.Once);
        }

        [Fact]
        public async Task CreateAsync_WhenCpfAlreadyExists_ThrowsConflictException()
        {
            // Arrange
            var dto = new ClienteCreateDto
            {
                Nome = "Maria Silva",
                Email = "maria@email.com",
                Celular = "11999998888",
                Cpf = "12345678901"
            };

            _repositoryMock.Setup(r => r.ExistsCpfAsync("12345678901", null))
                .ReturnsAsync(true);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<ConflictException>(() => _clienteService.CreateAsync(dto));
            Assert.Equal("Já existe um cliente cadastrado com este CPF.", ex.Message);
            _repositoryMock.Verify(r => r.AddAsync(It.IsAny<Cliente>()), Times.Never);
        }

        [Fact]
        public async Task CreateAsync_WhenCnpjAlreadyExists_ThrowsConflictException()
        {
            // Arrange
            var dto = new ClienteCreateDto
            {
                Nome = "Empresa Buffet LTDA",
                Email = "contato@buffet.com",
                Celular = "11999998888",
                Cnpj = "12345678000195"
            };

            _repositoryMock.Setup(r => r.ExistsCnpjAsync("12345678000195", null))
                .ReturnsAsync(true);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<ConflictException>(() => _clienteService.CreateAsync(dto));
            Assert.Equal("Já existe um cliente cadastrado com este CNPJ.", ex.Message);
            _repositoryMock.Verify(r => r.AddAsync(It.IsAny<Cliente>()), Times.Never);
        }

        [Fact]
        public async Task CreateAsync_WhenBothCpfAndCnpjProvided_ThrowsValidationException()
        {
            // Arrange
            var dto = new ClienteCreateDto
            {
                Nome = "Carlos",
                Email = "carlos@email.com",
                Celular = "11999998888",
                Cpf = "12345678901",
                Cnpj = "12345678000195"
            };

            // Act & Assert
            var ex = await Assert.ThrowsAsync<ValidationException>(() => _clienteService.CreateAsync(dto));
            Assert.Contains("simultaneamente", ex.Message);
        }

        [Fact]
        public async Task CreateAsync_WhenNeitherCpfNorCnpjProvided_ThrowsValidationException()
        {
            // Arrange
            var dto = new ClienteCreateDto
            {
                Nome = "Carlos",
                Email = "carlos@email.com",
                Celular = "11999998888"
            };

            // Act & Assert
            var ex = await Assert.ThrowsAsync<ValidationException>(() => _clienteService.CreateAsync(dto));
            Assert.Contains("obrigatório informar o CPF ou o CNPJ", ex.Message);
        }

        [Fact]
        public async Task CreateAsync_WhenBirthDateIsInFuture_ThrowsValidationException()
        {
            // Arrange
            var futureDate = DateOnly.FromDateTime(DateTime.Today.AddDays(5));
            var dto = new ClienteCreateDto
            {
                Nome = "Carlos",
                Email = "carlos@email.com",
                Celular = "11999998888",
                Cpf = "12345678901",
                DataNascimento = futureDate
            };

            // Act & Assert
            var ex = await Assert.ThrowsAsync<ValidationException>(() => _clienteService.CreateAsync(dto));
            Assert.Contains("futura", ex.Message);
        }

        [Fact]
        public async Task GetByIdAsync_WhenCustomerNotFound_ThrowsNotFoundException()
        {
            // Arrange
            _repositoryMock.Setup(r => r.GetByIdAsync(999))
                .ReturnsAsync((Cliente?)null);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<NotFoundException>(() => _clienteService.GetByIdAsync(999));
            Assert.Equal("Cliente com ID 999 não foi encontrado.", ex.Message);
        }

        [Fact]
        public async Task UpdateAsync_WhenCpfInUseByAnotherCustomer_ThrowsConflictException()
        {
            // Arrange
            var existingCustomer = new Cliente
            {
                Id = 1,
                Nome = "João",
                Email = "joao@email.com",
                Celular = "11999998888",
                Cpf = "11111111111"
            };

            var updateDto = new ClienteUpdateDto
            {
                Nome = "João Atualizado",
                Email = "joao@email.com",
                Celular = "11999998888",
                Cpf = "22222222222"
            };

            _repositoryMock.Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(existingCustomer);

            _repositoryMock.Setup(r => r.ExistsCpfAsync("22222222222", 1))
                .ReturnsAsync(true);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<ConflictException>(() => _clienteService.UpdateAsync(1, updateDto));
            Assert.Equal("Este CPF já está cadastrado para outro cliente.", ex.Message);
        }

        [Fact]
        public async Task DeleteAsync_WhenCustomerNotFound_ThrowsNotFoundException()
        {
            // Arrange
            _repositoryMock.Setup(r => r.GetByIdAsync(404))
                .ReturnsAsync((Cliente?)null);

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(() => _clienteService.DeleteAsync(404));
        }

        [Fact]
        public async Task DeleteAsync_WhenCustomerExists_RemovesCustomer()
        {
            // Arrange
            var existingCustomer = new Cliente { Id = 10, Nome = "Ana", Email = "ana@email.com", Celular = "11999998888" };
            _repositoryMock.Setup(r => r.GetByIdAsync(10))
                .ReturnsAsync(existingCustomer);

            // Act
            await _clienteService.DeleteAsync(10);

            // Assert
            _repositoryMock.Verify(r => r.DeleteAsync(existingCustomer), Times.Once);
        }
    }
}

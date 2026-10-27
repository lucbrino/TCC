using BuffetRental.DTOs;
using BuffetRental.Exceptions;
using BuffetRental.Models.Entities;
using BuffetRental.Repositories.Interfaces;
using BuffetRental.Services.Interfaces;

namespace BuffetRental.Services
{
    public class ItemService : IItemService
    {
        private readonly IItemRepository _itemRepository;

        public ItemService(IItemRepository itemRepository)
        {
            _itemRepository = itemRepository;
        }

        public async Task<IEnumerable<ItemResponseDto>> GetAllAsync(string? busca = null, string? categoria = null)
        {
            var items = await _itemRepository.GetAllAsync(busca, categoria);
            return items.Select(MapToResponseDto);
        }

        public async Task<ItemResponseDto> GetByIdAsync(long id)
        {
            var item = await _itemRepository.GetByIdAsync(id);
            if (item == null)
            {
                throw new NotFoundException($"Item com ID {id} não encontrado.");
            }

            return MapToResponseDto(item);
        }

        public async Task<ItemResponseDto> CreateAsync(ItemCreateDto dto)
        {
            ValidateCreateDto(dto);

            var codigoNormalizado = dto.Codigo.Trim().ToUpper();

            if (await _itemRepository.ExistsCodigoAsync(codigoNormalizado))
            {
                throw new ConflictException($"Já existe um item cadastrado com o código '{codigoNormalizado}'.");
            }

            var item = new Item
            {
                Codigo = codigoNormalizado,
                Nome = dto.Nome.Trim(),
                Categoria = dto.Categoria.Trim(),
                EstoqueTotal = dto.EstoqueTotal,
                Alugado = 0,
                ValorDiaria = dto.ValorDiaria,
                Descricao = dto.Descricao?.Trim()
            };

            var created = await _itemRepository.AddAsync(item);
            return MapToResponseDto(created);
        }

        public async Task<ItemResponseDto> UpdateAsync(long id, ItemUpdateDto dto)
        {
            ValidateUpdateDto(dto);

            var item = await _itemRepository.GetByIdAsync(id);
            if (item == null)
            {
                throw new NotFoundException($"Item com ID {id} não encontrado.");
            }

            var codigoNormalizado = dto.Codigo.Trim().ToUpper();

            if (await _itemRepository.ExistsCodigoAsync(codigoNormalizado, id))
            {
                throw new ConflictException($"Já existe outro item cadastrado com o código '{codigoNormalizado}'.");
            }

            item.Codigo = codigoNormalizado;
            item.Nome = dto.Nome.Trim();
            item.Categoria = dto.Categoria.Trim();
            item.EstoqueTotal = dto.EstoqueTotal;
            item.Alugado = dto.Alugado;
            item.ValorDiaria = dto.ValorDiaria;
            item.Descricao = dto.Descricao?.Trim();

            await _itemRepository.UpdateAsync(item);
            return MapToResponseDto(item);
        }

        public async Task DeleteAsync(long id)
        {
            var item = await _itemRepository.GetByIdAsync(id);
            if (item == null)
            {
                throw new NotFoundException($"Item com ID {id} não encontrado.");
            }

            if (item.Alugado > 0)
            {
                throw new ConflictException("Não é possível excluir um item que possui unidades alugadas em andamento.");
            }

            await _itemRepository.DeleteAsync(item);
        }

        private static void ValidateCreateDto(ItemCreateDto dto)
        {
            if (dto == null)
                throw new ValidationException("Os dados do item são obrigatórios.");

            if (string.IsNullOrWhiteSpace(dto.Codigo))
                throw new ValidationException("O código do item é obrigatório.");

            if (string.IsNullOrWhiteSpace(dto.Nome))
                throw new ValidationException("O nome do item é obrigatório.");

            if (string.IsNullOrWhiteSpace(dto.Categoria))
                throw new ValidationException("A categoria do item é obrigatória.");

            if (dto.EstoqueTotal < 0)
                throw new ValidationException("O estoque total não pode ser negativo.");

            if (dto.ValorDiaria <= 0)
                throw new ValidationException("O valor da diária deve ser maior que zero.");
        }

        private static void ValidateUpdateDto(ItemUpdateDto dto)
        {
            if (dto == null)
                throw new ValidationException("Os dados do item são obrigatórios.");

            if (string.IsNullOrWhiteSpace(dto.Codigo))
                throw new ValidationException("O código do item é obrigatório.");

            if (string.IsNullOrWhiteSpace(dto.Nome))
                throw new ValidationException("O nome do item é obrigatório.");

            if (string.IsNullOrWhiteSpace(dto.Categoria))
                throw new ValidationException("A categoria do item é obrigatória.");

            if (dto.EstoqueTotal < 0)
                throw new ValidationException("O estoque total não pode ser negativo.");

            if (dto.Alugado < 0)
                throw new ValidationException("A quantidade alugada não pode ser negativa.");

            if (dto.Alugado > dto.EstoqueTotal)
                throw new ValidationException("A quantidade alugada não pode ser superior ao estoque total.");

            if (dto.ValorDiaria <= 0)
                throw new ValidationException("O valor da diária deve ser maior que zero.");
        }

        private static ItemResponseDto MapToResponseDto(Item item)
        {
            return new ItemResponseDto
            {
                Id = item.Id,
                Codigo = item.Codigo,
                Nome = item.Nome,
                Categoria = item.Categoria,
                EstoqueTotal = item.EstoqueTotal,
                Alugado = item.Alugado,
                ValorDiaria = item.ValorDiaria,
                Descricao = item.Descricao
            };
        }
    }
}

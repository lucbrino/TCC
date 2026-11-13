using System.Text.RegularExpressions;
using BuffetRental.DTOs;
using BuffetRental.Exceptions;
using BuffetRental.Models.Entities;
using BuffetRental.Repositories.Interfaces;
using BuffetRental.Services.Interfaces;

namespace BuffetRental.Services
{
    public class ItemService : IItemService
    {
        private static readonly Dictionary<string, string> CategoryPrefixMap = new(StringComparer.OrdinalIgnoreCase)
        {
            { "Louças & Pratos", "LOU" },
            { "Taças & Copos", "TAC" },
            { "Talheres", "TAL" },
            { "Réchauds & Prataria", "REC" },
            { "Toalhas & Tecidos", "TOA" },
            { "Mobiliário", "MOB" },
            { "Louças", "LOU" },
            { "Taças", "TAC" }
        };

        private readonly IItemRepository _itemRepository;

        public ItemService(IItemRepository itemRepository)
        {
            _itemRepository = itemRepository;
        }

        private static string GetPrefixForCategory(string category)
        {
            if (string.IsNullOrWhiteSpace(category)) return "ITE";
            if (CategoryPrefixMap.TryGetValue(category.Trim(), out var prefix)) return prefix;
            var clean = Regex.Replace(category.Trim(), @"[^a-zA-Z]", "");
            return clean.Length >= 3 ? clean.Substring(0, 3).ToUpper() : "ITE";
        }

        private async Task<string> GetNextCodeAsync(string category)
        {
            var prefix = GetPrefixForCategory(category);
            var existingCodes = await _itemRepository.GetCodesByPrefixAsync(prefix);

            int maxSeq = 0;
            foreach (var code in existingCodes)
            {
                var match = Regex.Match(code.Trim(), @"-(\d+)$");
                if (match.Success && int.TryParse(match.Groups[1].Value, out int seq) && seq > maxSeq)
                {
                    maxSeq = seq;
                }
            }

            return $"{prefix}-{(maxSeq + 1):D3}";
        }

        public async Task<IEnumerable<ItemResponseDto>> GetAllAsync(string? search = null, string? category = null)
        {
            var items = await _itemRepository.GetAllAsync(search, category);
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
            if (string.IsNullOrWhiteSpace(dto.Code))
            {
                dto.Code = await GetNextCodeAsync(dto.Category);
            }

            ValidateCreateDto(dto);

            var normalizedCode = dto.Code.Trim().ToUpper();

            if (await _itemRepository.ExistsCodeAsync(normalizedCode))
            {
                throw new ConflictException($"Já existe um item cadastrado com o código '{normalizedCode}'.");
            }

            var item = new Item
            {
                Code = normalizedCode,
                Name = dto.Name.Trim(),
                Category = dto.Category.Trim(),
                TotalStock = dto.TotalStock,
                RentedQuantity = 0,
                DailyRate = dto.DailyRate,
                Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim()
            };

            var created = await _itemRepository.AddAsync(item);
            return MapToResponseDto(created);
        }

        public async Task<ItemResponseDto> UpdateAsync(long id, ItemUpdateDto dto)
        {
            var existing = await _itemRepository.GetByIdAsync(id);
            if (existing == null)
            {
                throw new NotFoundException($"Item com ID {id} não encontrado.");
            }

            ValidateUpdateDto(dto);

            var normalizedCode = dto.Code.Trim().ToUpper();

            if (await _itemRepository.ExistsCodeAsync(normalizedCode, id))
            {
                throw new ConflictException($"Já existe outro item cadastrado com o código '{normalizedCode}'.");
            }

            existing.Code = normalizedCode;
            existing.Name = dto.Name.Trim();
            existing.Category = dto.Category.Trim();
            existing.TotalStock = dto.TotalStock;
            existing.RentedQuantity = dto.RentedQuantity;
            existing.DailyRate = dto.DailyRate;
            existing.Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim();

            await _itemRepository.UpdateAsync(existing);
            return MapToResponseDto(existing);
        }

        public async Task DeleteAsync(long id)
        {
            var existing = await _itemRepository.GetByIdAsync(id);
            if (existing == null)
            {
                throw new NotFoundException($"Item com ID {id} não encontrado.");
            }

            if (existing.RentedQuantity > 0)
            {
                throw new ConflictException($"Não é possível excluir o item '{existing.Name}' pois existem unidades alugadas no momento.");
            }

            await _itemRepository.DeleteAsync(existing);
        }

        private static void ValidateCommon(ItemCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Code))
                throw new ValidationException("O código do item é obrigatório.");

            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new ValidationException("O nome do item é obrigatório.");

            if (string.IsNullOrWhiteSpace(dto.Category))
                throw new ValidationException("A categoria do item é obrigatória.");

            if (dto.TotalStock < 0)
                throw new ValidationException("O estoque total não pode ser negativo.");

            if (dto.DailyRate <= 0)
                throw new ValidationException("O valor da diária deve ser maior que zero.");
        }

        private static void ValidateCreateDto(ItemCreateDto dto) => ValidateCommon(dto);

        private static void ValidateUpdateDto(ItemUpdateDto dto)
        {
            ValidateCommon(dto);

            if (dto.RentedQuantity < 0)
                throw new ValidationException("A quantidade alugada não pode ser negativa.");

            if (dto.RentedQuantity > dto.TotalStock)
                throw new ValidationException("A quantidade alugada não pode ser superior ao estoque total.");
        }

        private static ItemResponseDto MapToResponseDto(Item item)
        {
            return new ItemResponseDto
            {
                Id = item.Id,
                Code = item.Code,
                Name = item.Name,
                Category = item.Category,
                TotalStock = item.TotalStock,
                RentedQuantity = item.RentedQuantity,
                DailyRate = item.DailyRate,
                Description = item.Description
            };
        }
    }
}

using BuffetRental.DTOs;
using BuffetRental.Exceptions;
using BuffetRental.Models.Entities;
using BuffetRental.Models.Enums;
using BuffetRental.Repositories.Interfaces;
using BuffetRental.Services.Interfaces;

namespace BuffetRental.Services
{
    public class QuoteService : IQuoteService
    {
        private readonly IQuoteRepository _quoteRepository;
        private readonly IItemRepository _itemRepository;
        private readonly IClientRepository _clientRepository;

        public QuoteService(
            IQuoteRepository quoteRepository,
            IItemRepository itemRepository,
            IClientRepository clientRepository)
        {
            _quoteRepository = quoteRepository;
            _itemRepository = itemRepository;
            _clientRepository = clientRepository;
        }

        public async Task<IEnumerable<QuoteResponseDto>> GetAllAsync(string? search = null, QuoteStatus? status = null)
        {
            var quotes = await _quoteRepository.GetAllAsync(search, status);
            return quotes.Select(MapToResponseDto);
        }

        public async Task<QuoteResponseDto> GetByIdAsync(long id)
        {
            var quote = await _quoteRepository.GetByIdAsync(id);
            if (quote == null)
            {
                throw new NotFoundException($"Orçamento com ID {id} não encontrado.");
            }

            return MapToResponseDto(quote);
        }

        public async Task<QuoteResponseDto> CreateAsync(QuoteCreateDto dto)
        {
            await ValidateClientExistsAsync(dto.ClientId);
            ValidateDates(dto.StartDate, dto.EndDate);

            if (dto.Items == null || dto.Items.Count == 0)
            {
                throw new ValidationException("O orçamento deve conter pelo menos um item.");
            }

            var days = CalculateDays(dto.StartDate, dto.EndDate);
            var quoteItems = await BuildQuoteItemsAsync(dto.Items, days);

            var rentalSubtotal = quoteItems.Sum(qi => qi.Subtotal);
            var total = rentalSubtotal + dto.Freight - dto.Discount;
            if (total < 0) total = 0;

            var nextNumber = await _quoteRepository.GenerateNextNumberAsync();

            var quote = new Quote
            {
                Number = nextNumber,
                ClientId = dto.ClientId,
                EventName = dto.EventName?.Trim(),
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Days = days,
                Freight = dto.Freight,
                Discount = dto.Discount,
                TotalAmount = total,
                Status = QuoteStatus.Pending,
                CreatedAt = DateTime.UtcNow,
                Items = quoteItems
            };

            var created = await _quoteRepository.AddAsync(quote);
            var reloaded = await _quoteRepository.GetByIdAsync(created.Id);
            return MapToResponseDto(reloaded ?? created);
        }

        public async Task<QuoteResponseDto> UpdateAsync(long id, QuoteUpdateDto dto)
        {
            var existing = await _quoteRepository.GetByIdAsync(id);
            if (existing == null)
            {
                throw new NotFoundException($"Orçamento com ID {id} não encontrado.");
            }

            if (existing.Status == QuoteStatus.Approved || existing.Status == QuoteStatus.Invoiced)
            {
                throw new ValidationException("Não é possível alterar um orçamento que já foi aprovado ou faturado.");
            }

            await ValidateClientExistsAsync(dto.ClientId);
            ValidateDates(dto.StartDate, dto.EndDate);

            if (dto.Items == null || dto.Items.Count == 0)
            {
                throw new ValidationException("O orçamento deve conter pelo menos um item.");
            }

            var days = CalculateDays(dto.StartDate, dto.EndDate);
            var quoteItems = await BuildQuoteItemsAsync(dto.Items, days);

            var rentalSubtotal = quoteItems.Sum(qi => qi.Subtotal);
            var total = rentalSubtotal + dto.Freight - dto.Discount;
            if (total < 0) total = 0;

            existing.ClientId = dto.ClientId;
            existing.EventName = dto.EventName?.Trim();
            existing.StartDate = dto.StartDate;
            existing.EndDate = dto.EndDate;
            existing.Days = days;
            existing.Freight = dto.Freight;
            existing.Discount = dto.Discount;
            existing.TotalAmount = total;
            existing.Items = quoteItems;

            await _quoteRepository.UpdateAsync(existing);
            var reloaded = await _quoteRepository.GetByIdAsync(existing.Id);
            return MapToResponseDto(reloaded ?? existing);
        }

        public async Task<QuoteResponseDto> ApproveAsync(long id)
        {
            var quote = await _quoteRepository.GetByIdAsync(id);
            if (quote == null)
            {
                throw new NotFoundException($"Orçamento com ID {id} não encontrado.");
            }

            if (quote.Status == QuoteStatus.Approved)
            {
                throw new ValidationException("O orçamento já está aprovado.");
            }

            if (quote.Status == QuoteStatus.Invoiced)
            {
                throw new ValidationException("O orçamento já foi faturado.");
            }

            // Reserva de estoque
            foreach (var qi in quote.Items)
            {
                var item = await _itemRepository.GetByIdAsync(qi.ItemId);
                if (item == null)
                {
                    throw new NotFoundException($"Item com ID {qi.ItemId} não encontrado.");
                }

                var available = item.TotalStock - item.RentedQuantity;
                if (qi.Quantity > available)
                {
                    throw new ConflictException(
                        $"Estoque insuficiente para o item '{item.Name}'. Disponível: {available}, Solicitado: {qi.Quantity}."
                    );
                }

                item.RentedQuantity += qi.Quantity;
                await _itemRepository.UpdateAsync(item);
            }

            quote.Status = QuoteStatus.Approved;
            await _quoteRepository.UpdateAsync(quote);

            return MapToResponseDto(quote);
        }

        public async Task<QuoteResponseDto> RejectAsync(long id)
        {
            var quote = await _quoteRepository.GetByIdAsync(id);
            if (quote == null)
            {
                throw new NotFoundException($"Orçamento com ID {id} não encontrado.");
            }

            if (quote.Status == QuoteStatus.Invoiced)
            {
                throw new ValidationException("Não é possível recusar um orçamento que já foi faturado.");
            }

            // Se estava aprovado, devolve o estoque
            if (quote.Status == QuoteStatus.Approved)
            {
                foreach (var qi in quote.Items)
                {
                    var item = await _itemRepository.GetByIdAsync(qi.ItemId);
                    if (item != null)
                    {
                        item.RentedQuantity = Math.Max(0, item.RentedQuantity - qi.Quantity);
                        await _itemRepository.UpdateAsync(item);
                    }
                }
            }

            quote.Status = QuoteStatus.Rejected;
            await _quoteRepository.UpdateAsync(quote);

            return MapToResponseDto(quote);
        }

        public async Task DeleteAsync(long id)
        {
            var quote = await _quoteRepository.GetByIdAsync(id);
            if (quote == null)
            {
                throw new NotFoundException($"Orçamento com ID {id} não encontrado.");
            }

            if (quote.Status == QuoteStatus.Approved || quote.Status == QuoteStatus.Invoiced)
            {
                throw new ConflictException("Não é possível excluir um orçamento aprovado ou faturado. Recuse-o antes.");
            }

            await _quoteRepository.DeleteAsync(quote);
        }

        private async Task ValidateClientExistsAsync(long clientId)
        {
            var client = await _clientRepository.GetByIdAsync(clientId);
            if (client == null)
            {
                throw new NotFoundException($"Cliente com ID {clientId} não encontrado.");
            }
        }

        private static void ValidateDates(DateOnly startDate, DateOnly endDate)
        {
            if (endDate < startDate)
            {
                throw new ValidationException("A data final deve ser posterior ou igual à data de início.");
            }
        }

        private static int CalculateDays(DateOnly startDate, DateOnly endDate)
        {
            var days = (endDate.DayNumber - startDate.DayNumber) + 1;
            return days < 1 ? 1 : days;
        }

        private async Task<List<QuoteItem>> BuildQuoteItemsAsync(List<QuoteItemRequestDto> itemsDto, int days)
        {
            var list = new List<QuoteItem>();

            foreach (var req in itemsDto)
            {
                if (req.Quantity <= 0)
                {
                    throw new ValidationException("A quantidade de cada item deve ser maior que zero.");
                }

                var item = await _itemRepository.GetByIdAsync(req.ItemId);
                if (item == null)
                {
                    throw new NotFoundException($"Item com ID {req.ItemId} não encontrado.");
                }

                var subtotal = req.Quantity * item.DailyRate * days;

                list.Add(new QuoteItem
                {
                    ItemId = item.Id,
                    Item = item,
                    Quantity = req.Quantity,
                    DailyRate = item.DailyRate,
                    Subtotal = subtotal
                });
            }

            return list;
        }

        private static QuoteResponseDto MapToResponseDto(Quote quote)
        {
            var rentalSubtotal = quote.Items.Sum(qi => qi.Subtotal);

            return new QuoteResponseDto
            {
                Id = quote.Id,
                Number = quote.Number,
                ClientId = quote.ClientId,
                ClientName = quote.Client?.Name ?? string.Empty,
                EventName = quote.EventName,
                StartDate = quote.StartDate,
                EndDate = quote.EndDate,
                Days = quote.Days,
                RentalSubtotal = rentalSubtotal,
                Freight = quote.Freight,
                Discount = quote.Discount,
                TotalAmount = quote.TotalAmount,
                Status = quote.Status,
                CreatedAt = quote.CreatedAt,
                Items = quote.Items.Select(qi => new QuoteItemResponseDto
                {
                    Id = qi.Id,
                    ItemId = qi.ItemId,
                    ItemCode = qi.Item?.Code ?? string.Empty,
                    ItemName = qi.Item?.Name ?? string.Empty,
                    Category = qi.Item?.Category ?? string.Empty,
                    DailyRate = qi.DailyRate,
                    Quantity = qi.Quantity,
                    Subtotal = qi.Subtotal
                }).ToList()
            };
        }
    }
}

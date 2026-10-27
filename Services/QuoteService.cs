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
        private readonly IClienteRepository _clienteRepository;
        private readonly IItemRepository _itemRepository;

        public QuoteService(
            IQuoteRepository quoteRepository,
            IClienteRepository clienteRepository,
            IItemRepository itemRepository)
        {
            _quoteRepository = quoteRepository;
            _clienteRepository = clienteRepository;
            _itemRepository = itemRepository;
        }

        public async Task<IEnumerable<QuoteResponseDto>> GetAllAsync(string? busca = null, QuoteStatus? status = null)
        {
            var quotes = await _quoteRepository.GetAllAsync(busca, status);
            return quotes.Select(MapToDto);
        }

        public async Task<QuoteResponseDto> GetByIdAsync(long id)
        {
            var quote = await _quoteRepository.GetByIdAsync(id);
            if (quote == null)
            {
                throw new NotFoundException($"Orçamento com ID {id} não encontrado.");
            }

            return MapToDto(quote);
        }

        public async Task<QuoteResponseDto> CreateAsync(QuoteCreateDto dto)
        {
            ValidateQuoteDates(dto.DataInicio, dto.DataFim);

            if (dto.Itens == null || dto.Itens.Count == 0)
            {
                throw new ValidationException("O orçamento deve conter pelo menos um item de acervo.");
            }

            var cliente = await _clienteRepository.GetByIdAsync(dto.ClienteId);
            if (cliente == null)
            {
                throw new NotFoundException($"Cliente com ID {dto.ClienteId} não encontrado.");
            }

            var dias = CalculateDays(dto.DataInicio, dto.DataFim);
            var numero = await _quoteRepository.GenerateNextNumeroAsync();

            var quote = new Quote
            {
                Numero = numero,
                ClienteId = dto.ClienteId,
                Cliente = cliente,
                Evento = dto.Evento?.Trim(),
                DataInicio = dto.DataInicio,
                DataFim = dto.DataFim,
                Dias = dias,
                Frete = dto.Frete,
                Desconto = dto.Desconto,
                Status = QuoteStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            decimal subtotalLocacao = 0;
            foreach (var itemDto in dto.Itens)
            {
                var item = await _itemRepository.GetByIdAsync(itemDto.ItemId);
                if (item == null)
                {
                    throw new NotFoundException($"Item de acervo com ID {itemDto.ItemId} não encontrado.");
                }

                var subtotalItem = item.ValorDiaria * itemDto.Quantidade * dias;
                subtotalLocacao += subtotalItem;

                quote.Itens.Add(new QuoteItem
                {
                    ItemId = item.Id,
                    Item = item,
                    Quantidade = itemDto.Quantidade,
                    ValorDiaria = item.ValorDiaria,
                    Subtotal = subtotalItem
                });
            }

            quote.ValorTotal = Math.Max(0, subtotalLocacao + dto.Frete - dto.Desconto);

            var created = await _quoteRepository.AddAsync(quote);
            return MapToDto(created);
        }

        public async Task<QuoteResponseDto> UpdateAsync(long id, QuoteUpdateDto dto)
        {
            var quote = await _quoteRepository.GetByIdAsync(id);
            if (quote == null)
            {
                throw new NotFoundException($"Orçamento com ID {id} não encontrado.");
            }

            if (quote.Status == QuoteStatus.Invoiced)
            {
                throw new ConflictException("Não é permitido alterar um orçamento já faturado.");
            }

            ValidateQuoteDates(dto.DataInicio, dto.DataFim);

            if (dto.Itens == null || dto.Itens.Count == 0)
            {
                throw new ValidationException("O orçamento deve conter pelo menos um item de acervo.");
            }

            var cliente = await _clienteRepository.GetByIdAsync(dto.ClienteId);
            if (cliente == null)
            {
                throw new NotFoundException($"Cliente com ID {dto.ClienteId} não encontrado.");
            }

            // Se o orçamento já estiver aprovado, liberar o estoque anterior antes de recalcular
            if (quote.Status == QuoteStatus.Approved)
            {
                foreach (var line in quote.Itens)
                {
                    var it = await _itemRepository.GetByIdAsync(line.ItemId);
                    if (it != null)
                    {
                        it.Alugado = Math.Max(0, it.Alugado - line.Quantidade);
                        await _itemRepository.UpdateAsync(it);
                    }
                }
            }

            var dias = CalculateDays(dto.DataInicio, dto.DataFim);
            quote.ClienteId = dto.ClienteId;
            quote.Cliente = cliente;
            quote.Evento = dto.Evento?.Trim();
            quote.DataInicio = dto.DataInicio;
            quote.DataFim = dto.DataFim;
            quote.Dias = dias;
            quote.Frete = dto.Frete;
            quote.Desconto = dto.Desconto;

            quote.Itens.Clear();
            decimal subtotalLocacao = 0;

            foreach (var itemDto in dto.Itens)
            {
                var item = await _itemRepository.GetByIdAsync(itemDto.ItemId);
                if (item == null)
                {
                    throw new NotFoundException($"Item de acervo com ID {itemDto.ItemId} não encontrado.");
                }

                if (quote.Status == QuoteStatus.Approved)
                {
                    var disponivel = item.EstoqueTotal - item.Alugado;
                    if (itemDto.Quantidade > disponivel)
                    {
                        throw new ConflictException($"Estoque insuficiente para o item '{item.Nome}'. Disponível: {disponivel}, Solicitado: {itemDto.Quantidade}.");
                    }
                    item.Alugado += itemDto.Quantidade;
                    await _itemRepository.UpdateAsync(item);
                }

                var subtotalItem = item.ValorDiaria * itemDto.Quantidade * dias;
                subtotalLocacao += subtotalItem;

                quote.Itens.Add(new QuoteItem
                {
                    QuoteId = quote.Id,
                    ItemId = item.Id,
                    Item = item,
                    Quantidade = itemDto.Quantidade,
                    ValorDiaria = item.ValorDiaria,
                    Subtotal = subtotalItem
                });
            }

            quote.ValorTotal = Math.Max(0, subtotalLocacao + dto.Frete - dto.Desconto);

            await _quoteRepository.UpdateAsync(quote);
            return MapToDto(quote);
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
                throw new ConflictException("O orçamento já está aprovado.");
            }

            if (quote.Status == QuoteStatus.Invoiced)
            {
                throw new ConflictException("O orçamento já foi faturado.");
            }

            // Verificar se todas as peças têm estoque suficiente
            foreach (var line in quote.Itens)
            {
                var item = await _itemRepository.GetByIdAsync(line.ItemId);
                if (item == null)
                {
                    throw new NotFoundException($"Item de acervo com ID {line.ItemId} não encontrado.");
                }

                var disponivel = item.EstoqueTotal - item.Alugado;
                if (line.Quantidade > disponivel)
                {
                    throw new ConflictException($"Estoque insuficiente para o item '{item.Nome}'. Disponível: {disponivel}, Solicitado: {line.Quantidade}.");
                }
            }

            // Reservar estoque
            foreach (var line in quote.Itens)
            {
                var item = await _itemRepository.GetByIdAsync(line.ItemId);
                if (item != null)
                {
                    item.Alugado += line.Quantidade;
                    await _itemRepository.UpdateAsync(item);
                }
            }

            quote.Status = QuoteStatus.Approved;
            await _quoteRepository.UpdateAsync(quote);

            return MapToDto(quote);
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
                throw new ConflictException("Não é possível recusar um orçamento já faturado.");
            }

            // Se estava aprovado, libera as peças alugadas
            if (quote.Status == QuoteStatus.Approved)
            {
                foreach (var line in quote.Itens)
                {
                    var item = await _itemRepository.GetByIdAsync(line.ItemId);
                    if (item != null)
                    {
                        item.Alugado = Math.Max(0, item.Alugado - line.Quantidade);
                        await _itemRepository.UpdateAsync(item);
                    }
                }
            }

            quote.Status = QuoteStatus.Rejected;
            await _quoteRepository.UpdateAsync(quote);

            return MapToDto(quote);
        }

        public async Task DeleteAsync(long id)
        {
            var quote = await _quoteRepository.GetByIdAsync(id);
            if (quote == null)
            {
                throw new NotFoundException($"Orçamento com ID {id} não encontrado.");
            }

            if (quote.Status == QuoteStatus.Invoiced)
            {
                throw new ConflictException("Não é possível excluir um orçamento já faturado.");
            }

            // Liberar estoque caso estivesse aprovado
            if (quote.Status == QuoteStatus.Approved)
            {
                foreach (var line in quote.Itens)
                {
                    var item = await _itemRepository.GetByIdAsync(line.ItemId);
                    if (item != null)
                    {
                        item.Alugado = Math.Max(0, item.Alugado - line.Quantidade);
                        await _itemRepository.UpdateAsync(item);
                    }
                }
            }

            await _quoteRepository.DeleteAsync(quote);
        }

        private static void ValidateQuoteDates(DateOnly inicio, DateOnly fim)
        {
            if (fim < inicio)
            {
                throw new ValidationException("A data de devolução não pode ser anterior à data de início/retirada.");
            }
        }

        private static int CalculateDays(DateOnly inicio, DateOnly fim)
        {
            var diff = fim.DayNumber - inicio.DayNumber;
            return Math.Max(1, diff);
        }

        private static QuoteResponseDto MapToDto(Quote q)
        {
            var subtotalLocacao = q.Itens.Sum(i => i.Subtotal);

            return new QuoteResponseDto
            {
                Id = q.Id,
                Numero = q.Numero,
                ClienteId = q.ClienteId,
                ClienteNome = q.Cliente?.Nome ?? string.Empty,
                Evento = q.Evento,
                DataInicio = q.DataInicio,
                DataFim = q.DataFim,
                Dias = q.Dias,
                SubtotalLocacao = subtotalLocacao,
                Frete = q.Frete,
                Desconto = q.Desconto,
                ValorTotal = q.ValorTotal,
                Status = q.Status,
                StatusDescricao = q.Status.ToString(),
                CreatedAt = q.CreatedAt,
                Itens = q.Itens.Select(i => new QuoteItemResponseDto
                {
                    Id = i.Id,
                    ItemId = i.ItemId,
                    Codigo = i.Item?.Codigo ?? string.Empty,
                    Nome = i.Item?.Nome ?? string.Empty,
                    Categoria = i.Item?.Categoria ?? string.Empty,
                    ValorDiaria = i.ValorDiaria,
                    Quantidade = i.Quantidade,
                    Subtotal = i.Subtotal
                }).ToList()
            };
        }
    }
}

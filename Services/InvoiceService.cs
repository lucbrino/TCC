using BuffetRental.DTOs;
using BuffetRental.Exceptions;
using BuffetRental.Models.Entities;
using BuffetRental.Models.Enums;
using BuffetRental.Repositories.Interfaces;
using BuffetRental.Services.Interfaces;

namespace BuffetRental.Services
{
    public class InvoiceService : IInvoiceService
    {
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly IQuoteRepository _quoteRepository;

        public InvoiceService(IInvoiceRepository invoiceRepository, IQuoteRepository quoteRepository)
        {
            _invoiceRepository = invoiceRepository;
            _quoteRepository = quoteRepository;
        }

        public async Task<IEnumerable<InvoiceResponseDto>> GetAllAsync(InvoiceStatus? status = null, string? search = null)
        {
            var invoices = await _invoiceRepository.GetAllAsync(status, search);
            return invoices.Select(MapToResponseDto);
        }

        public async Task<InvoiceResponseDto> GetByIdAsync(long id)
        {
            var invoice = await _invoiceRepository.GetByIdAsync(id);
            if (invoice == null)
            {
                throw new NotFoundException($"Fatura com ID {id} não encontrada.");
            }

            return MapToResponseDto(invoice);
        }

        public async Task<InvoiceResponseDto> GenerateFromQuoteAsync(long quoteId, InvoiceGenerateRequestDto? request = null)
        {
            var quote = await _quoteRepository.GetByIdAsync(quoteId);
            if (quote == null)
            {
                throw new NotFoundException($"Orçamento com ID {quoteId} não encontrado.");
            }

            if (quote.Status != QuoteStatus.Approved)
            {
                throw new ValidationException("Somente orçamentos aprovados podem ser faturados.");
            }

            var existingInvoice = await _invoiceRepository.GetByQuoteIdAsync(quoteId);
            if (existingInvoice != null && existingInvoice.Status != InvoiceStatus.Cancelled)
            {
                throw new ConflictException($"O orçamento '{quote.Number}' já possui uma fatura gerada ({existingInvoice.Number}).");
            }

            var dueDate = request?.DueDate ?? quote.StartDate;
            var nextNumber = await _invoiceRepository.GenerateNextNumberAsync();

            var invoice = new Invoice
            {
                Number = nextNumber,
                QuoteId = quote.Id,
                Quote = quote,
                TotalAmount = quote.TotalAmount,
                IssuedAt = DateTime.UtcNow,
                DueDate = dueDate,
                Status = InvoiceStatus.Open,
                Notes = request?.Notes
            };

            var created = await _invoiceRepository.AddAsync(invoice);

            quote.Status = QuoteStatus.Invoiced;
            await _quoteRepository.UpdateAsync(quote);

            return MapToResponseDto(created);
        }

        public async Task<InvoiceResponseDto> MarkAsPaidAsync(long id)
        {
            var invoice = await _invoiceRepository.GetByIdAsync(id);
            if (invoice == null)
            {
                throw new NotFoundException($"Fatura com ID {id} não encontrada.");
            }

            if (invoice.Status == InvoiceStatus.Paid)
            {
                throw new ValidationException("A fatura já está paga.");
            }

            if (invoice.Status == InvoiceStatus.Cancelled)
            {
                throw new ValidationException("Não é possível pagar uma fatura cancelada.");
            }

            invoice.Status = InvoiceStatus.Paid;
            invoice.PaidAt = DateTime.UtcNow;

            await _invoiceRepository.UpdateAsync(invoice);
            return MapToResponseDto(invoice);
        }

        public async Task<InvoiceResponseDto> CancelAsync(long id)
        {
            var invoice = await _invoiceRepository.GetByIdAsync(id);
            if (invoice == null)
            {
                throw new NotFoundException($"Fatura com ID {id} não encontrada.");
            }

            if (invoice.Status == InvoiceStatus.Paid)
            {
                throw new ConflictException("Não é possível cancelar uma fatura que já foi paga.");
            }

            invoice.Status = InvoiceStatus.Cancelled;
            await _invoiceRepository.UpdateAsync(invoice);

            var quote = invoice.Quote ?? await _quoteRepository.GetByIdAsync(invoice.QuoteId);
            if (quote != null && quote.Status == QuoteStatus.Invoiced)
            {
                quote.Status = QuoteStatus.Approved;
                await _quoteRepository.UpdateAsync(quote);
            }

            return MapToResponseDto(invoice);
        }

        private static InvoiceResponseDto MapToResponseDto(Invoice invoice)
        {
            return new InvoiceResponseDto
            {
                Id = invoice.Id,
                Number = invoice.Number,
                QuoteId = invoice.QuoteId,
                QuoteNumber = invoice.Quote?.Number ?? string.Empty,
                ClientId = invoice.Quote?.ClientId ?? 0,
                ClientName = invoice.Quote?.Client?.Name ?? string.Empty,
                TotalAmount = invoice.TotalAmount,
                IssuedAt = invoice.IssuedAt,
                DueDate = invoice.DueDate,
                PaidAt = invoice.PaidAt,
                Status = invoice.Status,
                Notes = invoice.Notes
            };
        }
    }
}

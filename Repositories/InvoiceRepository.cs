using BuffetRental.Data;
using BuffetRental.Models.Entities;
using BuffetRental.Models.Enums;
using BuffetRental.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BuffetRental.Repositories
{
    public class InvoiceRepository : IInvoiceRepository
    {
        private readonly AppDbContext _context;

        public InvoiceRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Invoice>> GetAllAsync(InvoiceStatus? status = null, string? search = null)
        {
            var query = _context.Invoices
                .Include(i => i.Quote)
                    .ThenInclude(q => q!.Client)
                .AsNoTracking()
                .AsQueryable();

            if (status.HasValue)
            {
                query = query.Where(i => i.Status == status.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(i =>
                    i.Number.ToLower().Contains(term) ||
                    (i.Quote != null && i.Quote.Number.ToLower().Contains(term)) ||
                    (i.Quote != null && i.Quote.Client != null && i.Quote.Client.Name.ToLower().Contains(term))
                );
            }

            return await query.OrderByDescending(i => i.IssuedAt).ToListAsync();
        }

        public async Task<Invoice?> GetByIdAsync(long id)
        {
            return await _context.Invoices
                .Include(i => i.Quote)
                    .ThenInclude(q => q!.Client)
                .FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<Invoice?> GetByQuoteIdAsync(long quoteId)
        {
            return await _context.Invoices
                .Include(i => i.Quote)
                    .ThenInclude(q => q!.Client)
                .FirstOrDefaultAsync(i => i.QuoteId == quoteId && i.Status != InvoiceStatus.Cancelled);
        }

        public async Task<string> GenerateNextNumberAsync()
        {
            var year = DateTime.UtcNow.Year;
            var prefix = $"FAT-{year}-";
            var existingNumbers = await _context.Invoices
                .Where(i => i.Number.StartsWith(prefix))
                .Select(i => i.Number)
                .ToListAsync();

            var maxSeq = 0;
            foreach (var num in existingNumbers)
            {
                var part = num.Substring(prefix.Length);
                if (int.TryParse(part, out var parsed) && parsed > maxSeq)
                {
                    maxSeq = parsed;
                }
            }

            return $"{prefix}{(maxSeq + 1):D3}";
        }

        public async Task<Invoice> AddAsync(Invoice invoice)
        {
            _context.Invoices.Add(invoice);
            await _context.SaveChangesAsync();
            return invoice;
        }

        public async Task UpdateAsync(Invoice invoice)
        {
            _context.Invoices.Update(invoice);
            await _context.SaveChangesAsync();
        }
    }
}

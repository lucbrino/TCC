using BuffetRental.Data;
using BuffetRental.Models.Entities;
using BuffetRental.Models.Enums;
using BuffetRental.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BuffetRental.Repositories
{
    public class QuoteRepository : IQuoteRepository
    {
        private readonly AppDbContext _context;

        public QuoteRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Quote>> GetAllAsync(string? search = null, QuoteStatus? status = null)
        {
            var query = _context.Quotes
                .Include(q => q.Client)
                .Include(q => q.Items)
                    .ThenInclude(qi => qi.Item)
                .AsNoTracking()
                .AsQueryable();

            if (status.HasValue)
            {
                query = query.Where(q => q.Status == status.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(q =>
                    q.Number.ToLower().Contains(term) ||
                    (q.EventName != null && q.EventName.ToLower().Contains(term)) ||
                    (q.Client != null && q.Client.Name.ToLower().Contains(term))
                );
            }

            return await query.OrderByDescending(q => q.CreatedAt).ToListAsync();
        }

        public async Task<Quote?> GetByIdAsync(long id)
        {
            return await _context.Quotes
                .Include(q => q.Client)
                .Include(q => q.Items)
                    .ThenInclude(qi => qi.Item)
                .FirstOrDefaultAsync(q => q.Id == id);
        }

        public async Task<Quote?> GetByNumberAsync(string number)
        {
            var numTrim = number.Trim().ToUpper();
            return await _context.Quotes
                .Include(q => q.Client)
                .Include(q => q.Items)
                    .ThenInclude(qi => qi.Item)
                .FirstOrDefaultAsync(q => q.Number.ToUpper() == numTrim);
        }

        public async Task<string> GenerateNextNumberAsync()
        {
            var year = DateTime.UtcNow.Year;
            var prefix = $"ORC-{year}-";
            var existingNumbers = await _context.Quotes
                .Where(q => q.Number.StartsWith(prefix))
                .Select(q => q.Number)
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

        public async Task<Quote> AddAsync(Quote quote)
        {
            _context.Quotes.Add(quote);
            await _context.SaveChangesAsync();
            return quote;
        }

        public async Task UpdateAsync(Quote quote)
        {
            _context.Quotes.Update(quote);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Quote quote)
        {
            _context.Quotes.Remove(quote);
            await _context.SaveChangesAsync();
        }
    }
}

using Domain.CpdDailies;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.EntityFramework;
using SqlServ4r.Repository;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.Cpd
{
    /// <summary>
    /// Repository for CPD Daily operations
    /// </summary>
    public class CpdDailyRepository : BaseRepository, ITransientDependency
    {
        public CpdDailyRepository(DreamContext context) : base(context)
        {
        }

        /// <summary>
        /// Get CPD Daily records by date key
        /// </summary>
        public async Task<List<CpdDaily>> GetByDateKeyAsync(DateOnly dateKey, CancellationToken ct = default)
        {
            return await _context.CpdDailies
                .Where(x => x.DateKey == dateKey)
                .OrderBy(x => x.Brand)
                .ThenBy(x => x.Pic)
                .ToListAsync(ct);
        }

        /// <summary>
        /// Get CPD Daily records by date key with filters
        /// </summary>
        public async Task<List<CpdDaily>> GetByDateKeyWithFiltersAsync(DateOnly dateKey, string? pic = null, string? brand = null, CancellationToken ct = default)
        {
            var query = _context.CpdDailies.Where(x => x.DateKey == dateKey);

            if (!string.IsNullOrWhiteSpace(pic))
                query = query.Where(x => x.Pic == pic);

            if (!string.IsNullOrWhiteSpace(brand))
                query = query.Where(x => x.Brand == brand);

            return await query
                .OrderBy(x => x.Brand)
                .ThenBy(x => x.Pic)
                .ToListAsync(ct);
        }

        /// <summary>
        /// Get CPD Daily record by business key hash and date
        /// </summary>
        public async Task<CpdDaily?> GetByBusinessKeyAsync(DateOnly dateKey, string businessKeyHash, CancellationToken ct = default)
        {
            return await _context.CpdDailies
                .FirstOrDefaultAsync(x => x.DateKey == dateKey && x.BusinessKeyHash == businessKeyHash, ct);
        }

        /// <summary>
        /// Get previous date key before the specified date
        /// </summary>
        public async Task<DateOnly?> GetPreviousDateKeyAsync(DateOnly dateKey, CancellationToken ct = default)
        {
            return await _context.CpdDailies
                .Where(x => x.DateKey < dateKey)
                .OrderByDescending(x => x.DateKey)
                .Select(x => x.DateKey)
                .FirstOrDefaultAsync(ct);
        }

        /// <summary>
        /// Get CPD Daily records by business key hashes
        /// </summary>
        public async Task<Dictionary<string, CpdDaily>> GetByBusinessKeyHashesAsync(DateOnly dateKey, IEnumerable<string> businessKeyHashes, CancellationToken ct = default)
        {
            return await _context.CpdDailies
                .Where(x => x.DateKey == dateKey && businessKeyHashes.Contains(x.BusinessKeyHash))
                .ToDictionaryAsync(x => x.BusinessKeyHash, x => x, ct);
        }

        /// <summary>
        /// Add CPD Daily record
        /// </summary>
        public async Task<CpdDaily> AddAsync(CpdDaily entity, CancellationToken ct = default)
        {
            _context.CpdDailies.Add(entity);
            await _context.SaveChangesAsync(ct);
            return entity;
        }

        /// <summary>
        /// Update CPD Daily record
        /// </summary>
        public async Task<CpdDaily> UpdateAsync(CpdDaily entity, CancellationToken ct = default)
        {
            _context.CpdDailies.Update(entity);
            await _context.SaveChangesAsync(ct);
            return entity;
        }

        /// <summary>
        /// Add multiple CPD Daily records
        /// </summary>
        public async Task AddRangeAsync(IEnumerable<CpdDaily> entities, CancellationToken ct = default)
        {
            _context.CpdDailies.AddRange(entities);
            await _context.SaveChangesAsync(ct);
        }
    }
}

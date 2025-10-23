using Contract.Cpd;
using Domain.CpdChanges;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.EntityFramework;
using SqlServ4r.Repository;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.Cpd
{
    /// <summary>
    /// Repository for CPD Changes operations
    /// </summary>
    public class CpdChangeRepository : BaseRepository, ITransientDependency
    {
        public CpdChangeRepository(DreamContext context) : base(context)
        {
        }

        /// <summary>
        /// Get CPD Changes by date key
        /// </summary>
        public async Task<List<CpdChange>> GetByDateKeyAsync(DateOnly dateKey, CancellationToken ct = default)
        {
            return await _context.CpdChanges
                .Where(x => x.DateKey == dateKey)
                .OrderBy(x => x.ChangeType)
                .ThenBy(x => x.Importance)
                .ThenBy(x => x.BusinessKeyHash)
                .ToListAsync(ct);
        }

        /// <summary>
        /// Get CPD Changes by date key and change type
        /// </summary>
        public async Task<List<CpdChange>> GetByDateKeyAndTypeAsync(DateOnly dateKey, string changeType, CancellationToken ct = default)
        {
            return await _context.CpdChanges
                .Where(x => x.DateKey == dateKey && x.ChangeType == changeType)
                .OrderBy(x => x.Importance)
                .ThenBy(x => x.BusinessKeyHash)
                .ToListAsync(ct);
        }

        /// <summary>
        /// Get CPD Changes summary by date range
        /// </summary>
        public async Task<List<CpdSummaryDto>> GetSummaryByDateRangeAsync(DateOnly from, DateOnly to, CancellationToken ct = default)
        {
            return await _context.CpdChanges
                .Where(x => x.DateKey >= from && x.DateKey <= to)
                .GroupBy(x => x.DateKey)
                .Select(g => new CpdSummaryDto
                {
                    DateKey = g.Key,
                    New = g.Count(x => x.ChangeType == "NEW"),
                    Removed = g.Count(x => x.ChangeType == "REMOVED"),
                    Changed = g.Count(x => x.ChangeType == "CHANGED")
                })
                .OrderBy(x => x.DateKey)
                .ToListAsync(ct);
        }

        /// <summary>
        /// Delete CPD Changes by date key
        /// </summary>
        public async Task DeleteByDateKeyAsync(DateOnly dateKey, CancellationToken ct = default)
        {
            await _context.CpdChanges
                .Where(x => x.DateKey == dateKey)
                .ExecuteDeleteAsync(ct);
        }

        /// <summary>
        /// Add CPD Change record
        /// </summary>
        public async Task<CpdChange> AddAsync(CpdChange entity, CancellationToken ct = default)
        {
            _context.CpdChanges.Add(entity);
            await _context.SaveChangesAsync(ct);
            return entity;
        }

        /// <summary>
        /// Add multiple CPD Change records
        /// </summary>
        public async Task AddRangeAsync(IEnumerable<CpdChange> entities, CancellationToken ct = default)
        {
            _context.CpdChanges.AddRange(entities);
            await _context.SaveChangesAsync(ct);
        }
    }
}

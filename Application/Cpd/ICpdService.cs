using Contract.Cpd;
using Contract.Base;
using Domain.CpdDailies;

namespace Application.Cpd
{
    /// <summary>
    /// Service interface for CPD operations
    /// </summary>
    public interface ICpdService
    {
        /// <summary>
        /// Import CPD data from Excel file
        /// </summary>
        Task<ResponseHttpBase<CpdImportResponse>> ImportAsync(ImportCpdRequest request, CancellationToken ct = default);
        
        /// <summary>
        /// Build diff between current and previous date
        /// </summary>
        Task<ResponseHttpBase<ChangesResponse>> BuildDiffAsync(DateOnly dateKey, CancellationToken ct = default);
        
        /// <summary>
        /// Get changes for a date range with optional filters
        /// </summary>
        Task<ResponseHttpBase<ChangesResponse>> GetChangesAsync(DateOnly fromDate, DateOnly toDate, string? changeType = null, string? importance = null, string? businessKeyHash = null, CancellationToken ct = default);
        
        /// <summary>
        /// Get summary statistics for a date range
        /// </summary>
        Task<ResponseHttpBaseList<CpdSummaryItem>> GetSummaryAsync(DateOnly from, DateOnly to, CancellationToken ct = default);
        
        /// <summary>
        /// Get comprehensive CPD report for dashboard
        /// </summary>
        Task<ResponseHttpBase<CpdReportResponse>> GetReportAsync(DateOnly from, DateOnly to, CancellationToken ct = default);
        
        /// <summary>
        /// Get snapshot items with optional filters (date range or single date)
        /// </summary>
        Task<ResponseHttpBaseList<CpdDaily>> GetItemsAsync(DateOnly fromDate, DateOnly toDate, string? pic = null, string? brand = null, string? position = null, int skip = 0, int take = 20, CancellationToken ct = default);
        
        /// <summary>
        /// Get detailed change information for a specific date
        /// </summary>
        Task<ResponseHttpBase<ChangesResponse>> GetChangeDetailsAsync(DateOnly dateKey, string? changeType = null, CancellationToken ct = default);
    }
}

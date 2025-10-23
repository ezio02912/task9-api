using Application.Cpd;
using Contract.Cpd;
using Contract.Base;
using Domain.CpdDailies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    /// <summary>
    /// CPD (Content Performance Dashboard) Controller
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class CpdController : ControllerBase
    {
        private readonly ICpdService _cpdService;
        private readonly ILogger<CpdController> _logger;

        public CpdController(ICpdService cpdService, ILogger<CpdController> logger)
        {
            _cpdService = cpdService;
            _logger = logger;
        }

        /// <summary>
        /// Upload and import CPD data from Excel file
        /// </summary>
        /// <param name="request">Import request with Excel data</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Import result with diff data</returns>
        [HttpPost("import")]
        public async Task<ResponseHttpBase<CpdImportResponse>> Import([FromBody] ImportCpdRequest request, CancellationToken ct = default)
        {
            try
            {
                if (request.ExcelBytes == null || request.ExcelBytes.Length == 0)
                {
                    return new ResponseHttpBase<CpdImportResponse>
                    {
                        Status = false,
                        Message = "No Excel data provided"
                    };
                }

                if (!string.IsNullOrEmpty(request.FileName) && !request.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
                {
                    return new ResponseHttpBase<CpdImportResponse>
                    {
                        Status = false,
                        Message = "Only Excel files (.xlsx) are supported"
                    };
                }

                var result = await _cpdService.ImportAsync(request, ct);
                
                // Auto build diff after import
                var diff = await _cpdService.BuildDiffAsync(request.DateKey, ct);
                
                if (result.Status && diff.Status)
                {
                    result.Data.Diff = diff.Data;
                }
                
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error importing CPD data for {DateKey}", request.DateKey);
                return new ResponseHttpBase<CpdImportResponse>
                {
                    Status = false,
                    Message = "An error occurred while importing the file"
                };
            }
        }

        /// <summary>
        /// Get changes for a specific date range
        /// </summary>
        [HttpGet("changes")]
        public async Task<ResponseHttpBase<ChangesResponse>> GetChanges(
            [FromQuery] DateOnly fromDate, 
            [FromQuery] DateOnly toDate, 
            [FromQuery] string? changeType = null,
            [FromQuery] string? importance = null,
            [FromQuery] string? businessKeyHash = null,
            CancellationToken ct = default)
        {
            try
            {
                return await _cpdService.GetChangesAsync(fromDate, toDate, changeType, importance, businessKeyHash, ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting changes for date range {FromDate} to {ToDate}", fromDate, toDate);
                return new ResponseHttpBase<ChangesResponse>
                {
                    Status = false,
                    Message = "An error occurred while retrieving changes"
                };
            }
        }

        /// <summary>
        /// Get summary statistics for a date range
        /// </summary>
        [HttpGet("summary")]
        public async Task<ResponseHttpBaseList<CpdSummaryItem>> GetSummary([FromQuery] DateOnly from, [FromQuery] DateOnly to, CancellationToken ct = default)
        {
            try
            {
                return await _cpdService.GetSummaryAsync(from, to, ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting summary from {From} to {To}", from, to);
                return new ResponseHttpBaseList<CpdSummaryItem>
                {
                    Status = false,
                    Message = "An error occurred while retrieving summary"
                };
            }
        }

        /// <summary>
        /// Get comprehensive CPD report for dashboard
        /// </summary>
        [HttpGet("report")]
        public async Task<ResponseHttpBase<CpdReportResponse>> GetReport([FromQuery] DateOnly from, [FromQuery] DateOnly to, CancellationToken ct = default)
        {
            try
            {
                return await _cpdService.GetReportAsync(from, to, ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting report from {From} to {To}", from, to);
                return new ResponseHttpBase<CpdReportResponse>
                {
                    Status = false,
                    Message = "An error occurred while retrieving report"
                };
            }
        }

        /// <summary>
        /// Get snapshot items with optional filters (date range)
        /// </summary>
        [HttpGet("items")]
        [AllowAnonymous]
        public async Task<ResponseHttpBaseList<CpdDaily>> GetItems(
            [FromQuery] DateOnly? fromDate = null, 
            [FromQuery] DateOnly? toDate = null,
            [FromQuery] string? pic = null, 
            [FromQuery] string? brand = null,
            [FromQuery] string? position = null,
            [FromQuery] int skip = 0,
            [FromQuery] int take = 20,
            CancellationToken ct = default)
        {
            try
            {
                // Determine date range - fromDate and toDate are required
                DateOnly startDate;
                DateOnly endDate;

                if (fromDate.HasValue && toDate.HasValue)
                {
                    // Use provided date range
                    startDate = fromDate.Value;
                    endDate = toDate.Value;
                }
                else if (fromDate.HasValue)
                {
                    // Only fromDate provided, use it as both start and end
                    startDate = fromDate.Value;
                    endDate = fromDate.Value;
                }
                else
                {
                    // No dates provided, default to today
                    startDate = DateOnly.FromDateTime(DateTime.Today);
                    endDate = DateOnly.FromDateTime(DateTime.Today);
                }

                return await _cpdService.GetItemsAsync(startDate, endDate, pic, brand, position, skip, take, ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting items for date range {FromDate} to {ToDate}", fromDate, toDate);
                return new ResponseHttpBaseList<CpdDaily>
                {
                    Status = false,
                    Message = "An error occurred while retrieving items"
                };
            }
        }

        /// <summary>
        /// Get detailed change information for a specific date
        /// </summary>
        [HttpGet("changes/detail")]
        public async Task<ResponseHttpBase<ChangesResponse>> GetChangeDetails([FromQuery] DateOnly dateKey, [FromQuery] string? changeType = null, CancellationToken ct = default)
        {
            try
            {
                return await _cpdService.GetChangeDetailsAsync(dateKey, changeType, ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting change details for {DateKey}", dateKey);
                return new ResponseHttpBase<ChangesResponse>
                {
                    Status = false,
                    Message = "An error occurred while retrieving change details"
                };
            }
        }
    }
}

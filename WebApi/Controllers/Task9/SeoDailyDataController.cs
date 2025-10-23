using Application.Task9.SeoDailyDatas;
using Contract.Task9.SeoDailyDatas;
using Contract.Base;
using Domain.DomainSearchs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    /// <summary>
    /// Controller for SEO Daily Data operations
    /// </summary>
    [ApiController]
    [Route("api/task9/seo-daily-data")]
    [Authorize]
    public class SeoDailyDataController : ControllerBase
    {
        private readonly ISeoDailyDataService _seoDailyDataService;
        private readonly ILogger<SeoDailyDataController> _logger;

        public SeoDailyDataController(ISeoDailyDataService seoDailyDataService, ILogger<SeoDailyDataController> logger)
        {
            _seoDailyDataService = seoDailyDataService;
            _logger = logger;
        }

        /// <summary>
        /// Upload SEO daily data from Excel file
        /// </summary>
        /// <param name="request">Upload request with Excel data</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Upload result</returns>
        [HttpPost("upload")]
        public async Task<ResponseHttpBase<UploadSeoDailyDataResponse>> Upload([FromBody] UploadSeoDailyDataRequest request, CancellationToken ct = default)
        {
            try
            {
                if (request.ExcelBytes == null || request.ExcelBytes.Length == 0)
                {
                    return new ResponseHttpBase<UploadSeoDailyDataResponse>
                    {
                        Status = false,
                        Message = "No Excel data provided"
                    };
                }

                if (!string.IsNullOrEmpty(request.FileName) && !request.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
                {
                    return new ResponseHttpBase<UploadSeoDailyDataResponse>
                    {
                        Status = false,
                        Message = "Only Excel files (.xlsx) are supported"
                    };
                }

                return await _seoDailyDataService.UploadAsync(request, ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading SEO daily data for {DataDate}", request.DataDate);
                return new ResponseHttpBase<UploadSeoDailyDataResponse>
                {
                    Status = false,
                    Message = "An error occurred while uploading the file"
                };
            }
        }

        /// <summary>
        /// Get SEO daily data with filtering and managed domains
        /// </summary>
        /// <param name="request">Filter request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Filtered SEO daily data</returns>
        [HttpPost("get-data")]
        public async Task<ResponseHttpBase<List<SeoDailyDataWithManagedDomainsDto>>> GetData([FromBody] GetSeoDailyDataRequest request, CancellationToken ct = default)
        {
            try
            {
                return await _seoDailyDataService.GetDataAsync(request, ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting SEO daily data");
                return new ResponseHttpBase<List<SeoDailyDataWithManagedDomainsDto>>
                {
                    Status = false,
                    Message = "An error occurred while retrieving data"
                };
            }
        }

        /// <summary>
        /// Get managed domains for a specific user (PIC)
        /// </summary>
        /// <param name="userName">User name (PIC)</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>List of managed domains</returns>
        [HttpGet("managed-domains/{userName}")]
        public async Task<ResponseHttpBase<List<DomainSearch>>> GetManagedDomains(string userName, CancellationToken ct = default)
        {
            try
            {
                return await _seoDailyDataService.GetManagedDomainsAsync(userName, ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting managed domains for user {UserName}", userName);
                return new ResponseHttpBase<List<DomainSearch>>
                {
                    Status = false,
                    Message = "An error occurred while retrieving managed domains"
                };
            }
        }

        /// <summary>
        /// Export SEO daily data to Excel
        /// </summary>
        /// <param name="request">Filter request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Excel file</returns>
        [HttpPost("export-excel")]
        public async Task<IActionResult> ExportExcel([FromBody] GetSeoDailyDataRequest request, CancellationToken ct = default)
        {
            try
            {
                var result = await _seoDailyDataService.GetDataAsync(request, ct);
                
                if (!result.Status)
                {
                    return BadRequest(result.Message);
                }

                // Create Excel file
                using var package = new OfficeOpenXml.ExcelPackage();
                var worksheet = package.Workbook.Worksheets.Add("SEO Daily Data");

                // Add headers
                worksheet.Cells[1, 1].Value = "Ngày";
                worksheet.Cells[1, 2].Value = "Brand";
                worksheet.Cells[1, 3].Value = "Keyword";
                worksheet.Cells[1, 4].Value = "Search Volume Tháng Trước";
                worksheet.Cells[1, 5].Value = "Search Volume Tháng Hiện Tại";
                worksheet.Cells[1, 6].Value = "Team";
                worksheet.Cells[1, 7].Value = "TOP 1";
                worksheet.Cells[1, 8].Value = "TOP 2";
                worksheet.Cells[1, 9].Value = "TOP 3";
                worksheet.Cells[1, 10].Value = "TOP 4";
                worksheet.Cells[1, 11].Value = "TOP 5";
                worksheet.Cells[1, 12].Value = "TOP 6";
                worksheet.Cells[1, 13].Value = "TOP 7";
                worksheet.Cells[1, 14].Value = "TOP 8";
                worksheet.Cells[1, 15].Value = "TOP 9";
                worksheet.Cells[1, 16].Value = "TOP 10";

                // Add data
                int row = 2;
                foreach (var item in result.Data)
                {
                    worksheet.Cells[row, 1].Value = item.DataDate.ToString("dd/MM/yyyy");
                    worksheet.Cells[row, 2].Value = item.BrandName ?? "";
                    worksheet.Cells[row, 3].Value = item.Keyword;
                    worksheet.Cells[row, 4].Value = item.SearchVolumePreviousMonth;
                    worksheet.Cells[row, 5].Value = item.SearchVolumeCurrentMonth;
                    worksheet.Cells[row, 6].Value = item.Team;
                    worksheet.Cells[row, 7].Value = item.Top1;
                    worksheet.Cells[row, 8].Value = item.Top2;
                    worksheet.Cells[row, 9].Value = item.Top3;
                    worksheet.Cells[row, 10].Value = item.Top4;
                    worksheet.Cells[row, 11].Value = item.Top5;
                    worksheet.Cells[row, 12].Value = item.Top6;
                    worksheet.Cells[row, 13].Value = item.Top7;
                    worksheet.Cells[row, 14].Value = item.Top8;
                    worksheet.Cells[row, 15].Value = item.Top9;
                    worksheet.Cells[row, 16].Value = item.Top10;
                    row++;
                }

                var fileName = $"SEO_Daily_Data_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                var fileBytes = package.GetAsByteArray();

                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error exporting SEO daily data to Excel");
                return BadRequest("An error occurred while exporting data");
            }
        }
    }
}

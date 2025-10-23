using Contract.Task9.SeoDailyDatas;
using Domain.Task9.SeoDailyDatas;
using Domain.DomainSearchs;
using Microsoft.Extensions.Logging;
using OfficeOpenXml;
using System.Text.RegularExpressions;
using Contract.Base;
using SqlServ4r.Repository.Task9.SeoDailyDatas;
using SqlServ4r.Repository.DomainSearchs;
using SqlServ4r.Repository.Users;
using Volo.Abp.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Application.Task9.SeoDailyDatas
{
    /// <summary>
    /// Service for handling SEO daily data operations
    /// </summary>
    public interface ISeoDailyDataService
    {
        Task<ResponseHttpBase<UploadSeoDailyDataResponse>> UploadAsync(UploadSeoDailyDataRequest request, CancellationToken ct = default);
        Task<ResponseHttpBase<List<SeoDailyDataWithManagedDomainsDto>>> GetDataAsync(GetSeoDailyDataRequest request, CancellationToken ct = default);
        Task<ResponseHttpBase<List<DomainSearch>>> GetManagedDomainsAsync(string userName, CancellationToken ct = default);
    }

    public class SeoDailyDataService : ServiceBase, ISeoDailyDataService, ITransientDependency
    {
        private readonly ILogger<SeoDailyDataService> _logger;
        private readonly SeoDailyDataRepository _seoDailyDataRepository;
        private readonly DomainSearchRepository _domainSearchRepository;
        private readonly UserRepository _userRepository;

        public SeoDailyDataService(
            ILogger<SeoDailyDataService> logger,
            SeoDailyDataRepository seoDailyDataRepository,
            DomainSearchRepository domainSearchRepository,
            UserRepository userRepository) : base()
        {
            _logger = logger;
            _seoDailyDataRepository = seoDailyDataRepository;
            _domainSearchRepository = domainSearchRepository;
            _userRepository = userRepository;
        }

        /// <summary>
        /// Upload SEO daily data from Excel file
        /// </summary>
        public async Task<ResponseHttpBase<UploadSeoDailyDataResponse>> UploadAsync(UploadSeoDailyDataRequest request, CancellationToken ct = default)
        {
            try
            {
                var response = new UploadSeoDailyDataResponse();
                var errors = new List<string>();

                if (request.ExcelBytes == null || request.ExcelBytes.Length == 0)
                {
                    return new ResponseHttpBase<UploadSeoDailyDataResponse>
                    {
                        Status = false,
                        Message = "No Excel data provided"
                    };
                }

                // Parse Excel file

                ExcelPackage.License.SetNonCommercialPersonal("NKai");
                using var package = new ExcelPackage(new MemoryStream(request.ExcelBytes));
                var worksheet = package.Workbook.Worksheets.FirstOrDefault();
                
                if (worksheet == null)
                {
                    return new ResponseHttpBase<UploadSeoDailyDataResponse>
                    {
                        Status = false,
                        Message = "No worksheet found in Excel file"
                    };
                }

                var rowCount = worksheet.Dimension?.Rows ?? 0;
                if (rowCount < 4)
                {
                    return new ResponseHttpBase<UploadSeoDailyDataResponse>
                    {
                        Status = false,
                        Message = "Excel file must contain at least 4 rows (3 header rows + data)"
                    };
                }

                // Delete existing data for the same date
                await DeleteByDateAsync(request.DataDate, ct);

                var seoDataList = new List<SeoDailyData>();

                // Process each row (skip 3 header rows, start from row 4)
                for (int row = 4; row <= rowCount; row++)
                {
                    try
                    {
                        var brandId = ParseIntValue(worksheet.Cells[row, 1]?.Value?.ToString());
                        var keyword = worksheet.Cells[row, 2]?.Value?.ToString()?.Trim();
                        
                        // Validate required fields
                        if (!brandId.HasValue)
                        {
                            errors.Add($"Dòng {row}: Thiếu Brand ID (cột A)");
                            response.FailedRecords++;
                            continue;
                        }
                        
                        if (string.IsNullOrEmpty(keyword))
                        {
                            errors.Add($"Dòng {row}: Thiếu Keyword (cột B)");
                            response.FailedRecords++;
                            continue;
                        }

                        var team = worksheet.Cells[row, 5]?.Value?.ToString()?.Trim() ?? "";
                        var searchVolumePrev = ParseIntValue(worksheet.Cells[row, 3]?.Value?.ToString());
                        var searchVolumeCurr = ParseIntValue(worksheet.Cells[row, 4]?.Value?.ToString());
                        
                        var seoData = new SeoDailyData
                        {
                            DataDate = request.DataDate,
                            Keyword = keyword,
                            SearchVolumePreviousMonth = searchVolumePrev,
                            SearchVolumeCurrentMonth = searchVolumeCurr,
                            Team = team,
                            BrandId = brandId,
                            Top1 = worksheet.Cells[row, 6]?.Value?.ToString()?.Trim(),
                            Top2 = worksheet.Cells[row, 7]?.Value?.ToString()?.Trim(),
                            Top3 = worksheet.Cells[row, 8]?.Value?.ToString()?.Trim(),
                            Top4 = worksheet.Cells[row, 9]?.Value?.ToString()?.Trim(),
                            Top5 = worksheet.Cells[row, 10]?.Value?.ToString()?.Trim(),
                            Top6 = worksheet.Cells[row, 11]?.Value?.ToString()?.Trim(),
                            Top7 = worksheet.Cells[row, 12]?.Value?.ToString()?.Trim(),
                            Top8 = worksheet.Cells[row, 13]?.Value?.ToString()?.Trim(),
                            Top9 = worksheet.Cells[row, 14]?.Value?.ToString()?.Trim(),
                            Top10 = worksheet.Cells[row, 15]?.Value?.ToString()?.Trim(),
                            CreatedAt = DateTime.UtcNow,
                            UpdatedAt = DateTime.UtcNow
                        };

                        seoDataList.Add(seoData);
                        response.SuccessRecords++;
                    }
                    catch (Exception ex)
                    {
                        errors.Add($"Dòng {row}: Lỗi xử lý - {ex.Message}");
                        response.FailedRecords++;
                    }
                }

                response.TotalRecords = seoDataList.Count;
                response.Errors = errors;

                // Save to database
                if (seoDataList.Any())
                {
                    await _seoDailyDataRepository.AddRangeAsync(seoDataList, true); // Auto-save = true
                    response.Data = seoDataList.Select(MapToDto).ToList();
                }

                return new ResponseHttpBase<UploadSeoDailyDataResponse>
                {
                    Status = true,
                    Message = $"Successfully processed {response.SuccessRecords} records",
                    Data = response
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading SEO daily data for {DataDate}", request.DataDate);
                return new ResponseHttpBase<UploadSeoDailyDataResponse>
                {
                    Status = false,
                    Message = "An error occurred while processing the file"
                };
            }
        }

        /// <summary>
        /// Get SEO daily data with managed domains filtering
        /// </summary>
        public async Task<ResponseHttpBase<List<SeoDailyDataWithManagedDomainsDto>>> GetDataAsync(GetSeoDailyDataRequest request, CancellationToken ct = default)
        {
            try
            {
                // Get user fullname from UserId if provided
                string? userName = request.UserName;
                if (request.UserId.HasValue && string.IsNullOrEmpty(userName))
                {
                    var user = await _userRepository.GetAsync(x => x.Id == request.UserId.Value);
                    if (user != null)
                    {
                        userName = $"{user.LastName} {user.FirstName}".Trim().ToLower();
                    }
                }

                // Get managed domains for the user first
                var managedDomains = new List<DomainSearch>();
                if (!string.IsNullOrEmpty(userName))
                {
                    var managedDomainsResponse = await GetManagedDomainsAsync(userName, ct);
                    if (managedDomainsResponse.Status)
                    {
                        managedDomains = managedDomainsResponse.Data ?? new List<DomainSearch>();
                    }
                }

                var query = _seoDailyDataRepository.GetQueryable()
                    .Include(x => x.Brand) // Include Brand for sorting and displaying
                    .AsQueryable();

                // Apply date filter
                if (request.FromDate.HasValue)
                {
                    query = query.Where(x => x.DataDate >= request.FromDate.Value);
                }
                if (request.ToDate.HasValue)
                {
                    query = query.Where(x => x.DataDate <= request.ToDate.Value);
                }

                // Apply team filter
                if (!string.IsNullOrEmpty(request.Team))
                {
                    query = query.Where(x => x.Team == request.Team);
                }

                // Apply keyword filter
                if (!string.IsNullOrEmpty(request.Keyword))
                {
                    query = query.Where(x => x.Keyword.Contains(request.Keyword));
                }  
                
                if (!string.IsNullOrEmpty(request.Domain))
                {
                    query = query.Where(x => x.Top1.Contains(request.Domain)
                    || x.Top2.Contains(request.Domain)
                    || x.Top3.Contains(request.Domain)
                    || x.Top4.Contains(request.Domain)
                    || x.Top5.Contains(request.Domain)
                    || x.Top6.Contains(request.Domain)
                    || x.Top7.Contains(request.Domain)
                    || x.Top8.Contains(request.Domain)
                    || x.Top9.Contains(request.Domain)
                    || x.Top10.Contains(request.Domain)
                    );
                }

                // Sort by Brand.Odx (ascending - lowest first), then by DataDate descending, then by Keyword
                var data = await query
                    .OrderBy(x => x.Brand != null ? x.Brand.Odx ?? int.MaxValue : int.MaxValue) // Brands with lowest Odx first, nulls last
                    .ThenByDescending(x => x.DataDate)
                    .ThenBy(x => x.Keyword)
                    .ToListAsync(ct);
                    
                var result = new List<SeoDailyDataWithManagedDomainsDto>();

                foreach (var item in data)
                {
                    var dto = MapToDtoWithManagedDomains(item, managedDomains);
                    
                    // Filter: Only include rows with managed domains if requested
                    if (request.OnlyManagedDomains)
                    {
                        var hasManagedDomain = dto.IsManagedDomain.Values.Any(isManaged => isManaged);
                        if (!hasManagedDomain)
                        {
                            continue; // Skip this row if no managed domains
                        }
                    }
                    
                    result.Add(dto);
                }

                return new ResponseHttpBase<List<SeoDailyDataWithManagedDomainsDto>>
                {
                    Status = true,
                    Data = result
                };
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
        public async Task<ResponseHttpBase<List<DomainSearch>>> GetManagedDomainsAsync(string userName, CancellationToken ct = default)
        {
            try
            {
                // Get all domains first, then filter in memory to avoid EF translation issues
                var allDomains = await _domainSearchRepository.GetListAsync(x => x.Pic != null
                && x.Pic.Trim().ToLower() == userName);
                return new ResponseHttpBase<List<DomainSearch>>
                {
                    Status = true,
                    Data = allDomains
                };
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

        private async Task DeleteByDateAsync(DateTime dataDate, CancellationToken ct = default)
        {
            var existingData = await _seoDailyDataRepository.GetListAsync(x => x.DataDate.Date == dataDate.Date);
            if (existingData.Any())
            {
                _seoDailyDataRepository.RemoveRange(existingData, true); // Auto-save = true
            }
        }

        private int? ParseIntValue(string? value)
        {
            if (string.IsNullOrEmpty(value))
                return null;

            // Remove commas and other formatting
            var cleanValue = Regex.Replace(value, @"[^\d]", "");
            if (int.TryParse(cleanValue, out int result))
                return result;

            return null;
        }

        private SeoDailyDataDto MapToDto(SeoDailyData entity)
        {
            return new SeoDailyDataDto
            {
                Id = entity.Id,
                DataDate = entity.DataDate,
                Keyword = entity.Keyword,
                SearchVolumePreviousMonth = entity.SearchVolumePreviousMonth,
                SearchVolumeCurrentMonth = entity.SearchVolumeCurrentMonth,
                Team = entity.Team,
                BrandId = entity.BrandId,
                BrandName = entity.Brand?.Name,
                BrandOdx = entity.Brand?.Odx,
                Top1 = entity.Top1,
                Top2 = entity.Top2,
                Top3 = entity.Top3,
                Top4 = entity.Top4,
                Top5 = entity.Top5,
                Top6 = entity.Top6,
                Top7 = entity.Top7,
                Top8 = entity.Top8,
                Top9 = entity.Top9,
                Top10 = entity.Top10,
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt
            };
        }

        private SeoDailyDataWithManagedDomainsDto MapToDtoWithManagedDomains(SeoDailyData entity, List<DomainSearch> managedDomains)
        {
            var dto = new SeoDailyDataWithManagedDomainsDto
            {
                Id = entity.Id,
                DataDate = entity.DataDate,
                Keyword = entity.Keyword,
                SearchVolumePreviousMonth = entity.SearchVolumePreviousMonth,
                SearchVolumeCurrentMonth = entity.SearchVolumeCurrentMonth,
                Team = entity.Team,
                BrandId = entity.BrandId,
                BrandName = entity.Brand?.Name,
                BrandOdx = entity.Brand?.Odx,
                Top1 = entity.Top1,
                Top2 = entity.Top2,
                Top3 = entity.Top3,
                Top4 = entity.Top4,
                Top5 = entity.Top5,
                Top6 = entity.Top6,
                Top7 = entity.Top7,
                Top8 = entity.Top8,
                Top9 = entity.Top9,
                Top10 = entity.Top10,
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt,
                ManagedDomains = managedDomains.Select(x => x.Domain).ToList()
            };

            // Check which domains are managed (with normalized comparison)
            var topDomains = new[] { entity.Top1, entity.Top2, entity.Top3, entity.Top4, entity.Top5,
                                   entity.Top6, entity.Top7, entity.Top8, entity.Top9, entity.Top10 };

            foreach (var domain in topDomains)
            {
                if (!string.IsNullOrEmpty(domain))
                {
                    var normalizedDomain = domain.Trim().ToLowerInvariant();
                    dto.IsManagedDomain[domain] = managedDomains.Any(x => 
                        x.Domain != null && x.Domain.Trim().ToLowerInvariant() == normalizedDomain);
                }
            }

            return dto;
        }
    }
}

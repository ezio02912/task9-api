using Contract.Base;
using Contract.Keywords;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.Keywords;
using Volo.Abp.DependencyInjection;
using OfficeOpenXml;

namespace Application.Keywords
{
    public class KeywordMonthlyMetricService : ServiceBase, IKeywordMonthlyMetricService, ITransientDependency
    {
        private readonly KeywordMonthlyMetricRepository _kmmRepository;
        private readonly KeywordRepository _keywordRepository;

        public KeywordMonthlyMetricService(KeywordMonthlyMetricRepository kmmRepository, KeywordRepository keywordRepository)
        {
            _kmmRepository = kmmRepository;
            _keywordRepository = keywordRepository;
        }

        public async Task<ResponseHttpBaseList<KeywordMonthlyMetricDto>> GetListAsync(long keywordId)
        {
            var res = new ResponseHttpBaseList<KeywordMonthlyMetricDto>();
            try
            {
                var query = _kmmRepository.GetQueryable().Where(x => x.KeywordId == keywordId);
                var items = await query
                    .OrderBy(x => x.YearMonth)
                    .Select(x => new KeywordMonthlyMetricDto
                    {
                        KeywordId = x.KeywordId,
                        YearMonth = x.YearMonth,
                        SearchVol = x.SearchVol
                    })
                    .ToListAsync();
                res.Data = items;
                res.Total = items.Count;
                return res;
            }
            catch (Exception ex)
            {
                res.Status = false;
                res.Message = ex.Message;
                return res;
            }
        }

        public async Task<ResponseHttpBase<KeywordMonthlyMetricDto>> UpsertAsync(CreateUpdateKeywordMonthlyMetricDto input)
        {
            var res = new ResponseHttpBase<KeywordMonthlyMetricDto>();
            try
            {
                var entity = await _kmmRepository.FirstOrDefaultAsync(x => x.KeywordId == input.KeywordId && x.YearMonth == input.YearMonth);
                if (entity == null)
                {
                    entity = new Domain.Keywords.KeywordMonthlyMetric
                    {
                        KeywordId = input.KeywordId,
                        YearMonth = input.YearMonth,
                        SearchVol = input.SearchVol
                    };
                    await _kmmRepository.AddAsync(entity);
                }
                else
                {
                    entity.SearchVol = input.SearchVol;
                    await _kmmRepository.UpdateAsync(entity);
                }

                res.Data = new KeywordMonthlyMetricDto
                {
                    KeywordId = entity.KeywordId,
                    YearMonth = entity.YearMonth,
                    SearchVol = entity.SearchVol
                };
                return res;
            }
            catch (Exception ex)
            {
                res.Status = false;
                res.Message = ex.Message;
                return res;
            }
        }

        public async Task<ResponseHttpBaseBool> DeleteAsync(long keywordId, string yearMonth)
        {
            var res = new ResponseHttpBaseBool();
            try
            {
                var entity = await _kmmRepository.FirstOrDefaultAsync(x => x.KeywordId == keywordId && x.YearMonth == yearMonth);
                if (entity == null)
                {
                    res.Status = false;
                    res.Message = "Not found";
                    return res;
                }
                _kmmRepository.Remove(entity);
                res.Data = true;
                return res;
            }
            catch (Exception ex)
            {
                res.Status = false;
                res.Message = ex.Message;
                return res;
            }
        }

        public async Task<ResponseHttpBaseBool> ImportExcelAsync(ImportRequestBase req)
        {
            try
            {
                var keywords = await _keywordRepository.GetListAsync(null);
                var existingMetrics = await _kmmRepository.GetListAsync(null);
                
                using var stream = new MemoryStream(req.ExcelBytes);
                ExcelPackage.License.SetNonCommercialPersonal("NKai");
                using var package = new ExcelPackage(stream);
                var worksheet = package.Workbook.Worksheets["Rawdata"];
                
                if (worksheet == null)
                {
                    return new ResponseHttpBaseBool
                    {
                        Status = false,
                        Message = "Không tìm thấy sheet Rawdata trong file Excel"
                    };
                }

                var metricsToInsert = new List<Domain.Keywords.KeywordMonthlyMetric>();
                var metricsToUpdate = new List<Domain.Keywords.KeywordMonthlyMetric>();
                
                // Main logic import file 
                int row = 2; // Start from row 2
                var endRow = worksheet.Dimension.End.Row;

                while (row <= endRow)
                {
                    var keywordText = worksheet.Cells[row, 1].Value?.ToString()?.Trim() ?? string.Empty;
                    var yearMonth = worksheet.Cells[row, 2].Value?.ToString()?.Trim() ?? string.Empty;
                    var searchVolStr = worksheet.Cells[row, 3].Value?.ToString()?.Trim() ?? string.Empty;
                    
                    if (string.IsNullOrEmpty(keywordText) || string.IsNullOrEmpty(yearMonth) || string.IsNullOrEmpty(searchVolStr))
                    {
                        row++;
                        continue;
                    }

                    // Validate yearMonth format (YYYY-MM)
                    if (!System.Text.RegularExpressions.Regex.IsMatch(yearMonth, @"^\d{4}-\d{2}$"))
                    {
                        throw new Exception($"Định dạng tháng không hợp lệ '{yearMonth}' tại dòng {row}. Định dạng đúng: YYYY-MM");
                    }

                    if (!int.TryParse(searchVolStr, out int searchVol))
                    {
                        throw new Exception($"Search volume không hợp lệ '{searchVolStr}' tại dòng {row}");
                    }

                    var keyword = keywords.FirstOrDefault(x => x.KeywordText.Equals(keywordText, StringComparison.Ordinal));
                    if (keyword == null)
                    {
                        throw new Exception($"Không tìm thấy keyword '{keywordText}' tại dòng {row}");
                    }

                    // Check if metric already exists for this keyword and month
                    var existingMetric = existingMetrics.FirstOrDefault(x => x.KeywordId == keyword.Id && x.YearMonth == yearMonth);
                    if (existingMetric != null)
                    {
                        // Update existing metric
                        existingMetric.SearchVol = searchVol;
                        metricsToUpdate.Add(existingMetric);
                    }
                    else
                    {
                        // Insert new metric
                        metricsToInsert.Add(new Domain.Keywords.KeywordMonthlyMetric
                        {
                            KeywordId = keyword.Id,
                            YearMonth = yearMonth,
                            SearchVol = searchVol
                        });
                    }
                    row++;
                }

                // Execute updates and inserts
                if (metricsToUpdate.Any())
                {
                    foreach (var metric in metricsToUpdate)
                    {
                        await _kmmRepository.UpdateAsync(metric);
                    }
                }

                if (metricsToInsert.Any())
                {
                    await _kmmRepository.AddRangeAsync(metricsToInsert);
                }

                var totalProcessed = metricsToInsert.Count + metricsToUpdate.Count;
                return new ResponseHttpBaseBool
                {
                    Status = true,
                    Message = $"Import thành công {totalProcessed} metric(s). Insert: {metricsToInsert.Count}, Update: {metricsToUpdate.Count}"
                };
            }
            catch (Exception ex)
            {
                return new ResponseHttpBaseBool
                {
                    Status = false,
                    Message = ex.Message
                };
            }
        }
    }
}



using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Contract.Cpd;
using Contract.Base;
using Domain.CpdDailies;
using Domain.CpdChanges;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OfficeOpenXml;
using SqlServ4r.EntityFramework;
using SqlServ4r.Repository.Cpd;
using Volo.Abp.DependencyInjection;

namespace Application.Cpd
{
    /// <summary>
    /// Service implementation for CPD operations
    /// </summary>
    public class CpdService : ServiceBase, ICpdService, ITransientDependency
    {
        private readonly DreamContext _context;
        private readonly CpdDailyRepository _cpdDailyRepository;
        private readonly CpdChangeRepository _cpdChangeRepository;
        private readonly ILogger<CpdService> _logger;

        public CpdService(DreamContext context, 
            CpdDailyRepository cpdDailyRepository,
            CpdChangeRepository cpdChangeRepository,
            ILogger<CpdService> logger) : base()
        {
            _context = context;
            _cpdDailyRepository = cpdDailyRepository;
            _cpdChangeRepository = cpdChangeRepository;
            _logger = logger;
        }

        public async Task<ResponseHttpBase<CpdImportResponse>> ImportAsync(ImportCpdRequest request, CancellationToken ct = default)
        {
            var response = new ResponseHttpBase<CpdImportResponse>();
            
            try
            {
                // Set EPPlus license context
                ExcelPackage.License.SetNonCommercialPersonal("NKai");
                using var stream = new MemoryStream(request.ExcelBytes);
                using var package = new ExcelPackage(stream);
                var worksheet = package.Workbook.Worksheets.FirstOrDefault();
                
                if (worksheet == null)
                {
                    response.Status = false;
                    response.Message = "Excel file does not contain any worksheets";
                    return response;
                }

                var rows = ParseExcelRows(worksheet);
                var importBatchId = Guid.NewGuid();
                
                var inserted = 0;
                var updated = 0;

                foreach (var row in rows)
                {
                    var businessKeyHash = CalculateBusinessKeyHash(row.Publink, row.Brand, row.Position);
                    var contentHash = CalculateContentHash(row);

                    var existing = await _context.CpdDailies
                        .FirstOrDefaultAsync(x => x.DateKey == request.DateKey && x.BusinessKeyHash == businessKeyHash, ct);

                    if (existing == null)
                    {
                        // Insert new record
                        var newRecord = new CpdDaily
                        {
                            DateKey = request.DateKey,
                            Pic = row.Pic,
                            Publink = row.Publink,
                            Brand = row.Brand,
                            Position = row.Position,
                            OriginalLink = row.OriginalLink,
                            ShortLink = row.ShortLink,
                            FolderBanner = row.FolderBanner,
                            FileNameBanner = row.FileNameBanner,
                            XpathLive = row.XpathLive,
                            Dimension = row.Dimension,
                            ShortlinkCheck = row.ShortlinkCheck,
                            Status = row.Status,
                            AltStatus = row.AltStatus,
                            TitleStatus = row.TitleStatus,
                            BannerCheckNote = row.BannerCheckNote,
                            BusinessKeyHash = businessKeyHash,
                            ContentHash = contentHash,
                            ImportBatchId = importBatchId,
                            CreatedAt = DateTime.UtcNow
                        };

                        _context.CpdDailies.Add(newRecord);
                        inserted++;
                    }
                    else
                    {
                        // Update existing record if content changed
                        if (existing.ContentHash != contentHash)
                        {
                            existing.Pic = row.Pic;
                            existing.Publink = row.Publink;
                            existing.Brand = row.Brand;
                            existing.Position = row.Position;
                            existing.OriginalLink = row.OriginalLink;
                            existing.ShortLink = row.ShortLink;
                            existing.FolderBanner = row.FolderBanner;
                            existing.FileNameBanner = row.FileNameBanner;
                            existing.XpathLive = row.XpathLive;
                            existing.Dimension = row.Dimension;
                            existing.ShortlinkCheck = row.ShortlinkCheck;
                            existing.Status = row.Status;
                            existing.AltStatus = row.AltStatus;
                            existing.TitleStatus = row.TitleStatus;
                            existing.BannerCheckNote = row.BannerCheckNote;
                            existing.ContentHash = contentHash;
                            existing.ImportBatchId = importBatchId;
                            existing.CreatedAt = DateTime.UtcNow;

                            updated++;
                        }
                    }
                }

                await _context.SaveChangesAsync(ct);

                _logger.LogInformation("CPD import completed for {DateKey}: {Inserted} inserted, {Updated} updated, {Total} total rows", 
                    request.DateKey, inserted, updated, rows.Count);

                response.Data = new CpdImportResponse
                {
                    DateKey = request.DateKey,
                    Inserted = inserted,
                    Updated = updated,
                    TotalRows = rows.Count
                };
                response.Message = string.Empty;
                response.Total = rows.Count;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error importing CPD data for {DateKey}", request.DateKey);
                
                response.Message = "An error occurred while importing the file";
            }
            
            return response;
        }

        public async Task<ResponseHttpBase<ChangesResponse>> BuildDiffAsync(DateOnly dateKey, CancellationToken ct = default)
        {
            var response = new ResponseHttpBase<ChangesResponse>();
            
            try
            {
                // Find previous date
                var previousDate = await _context.CpdDailies
                    .Where(x => x.DateKey < dateKey)
                    .OrderByDescending(x => x.DateKey)
                    .Select(x => x.DateKey)
                    .FirstOrDefaultAsync(ct);

                if (previousDate == default)
                {
                    // No previous data, all current data is NEW
                    var currentData = await _context.CpdDailies
                        .Where(x => x.DateKey == dateKey)
                        .ToListAsync(ct);

                    var newItems = currentData.Select(x => new ChangeRow
                    {
                        ChangeType = "NEW",
                        Publink = x.Publink ?? string.Empty,
                        Brand = x.Brand ?? string.Empty,
                        Position = x.Position ?? string.Empty,
                        ChangeFlags = null,
                        ChangedColumns = null,
                        Importance = 1
                    }).ToList();

                    response.Data = new ChangesResponse
                    {
                        DateKey = dateKey,
                        PreviousDate = previousDate,
                        NewCount = newItems.Count,
                        RemovedCount = 0,
                        ChangedCount = 0,
                        Items = newItems
                    };
                    response.Message = string.Empty;
                    response.Total = newItems.Count;
                    return response;
                }

                // Get current and previous data
                var currentHashes = await _context.CpdDailies
                    .Where(x => x.DateKey == dateKey)
                    .ToDictionaryAsync(x => x.BusinessKeyHash, x => x, ct);

                var previousHashes = await _context.CpdDailies
                    .Where(x => x.DateKey == previousDate)
                    .ToDictionaryAsync(x => x.BusinessKeyHash, x => x, ct);

                var changes = new List<ChangeRow>();

                // Find NEW items
                var newItemHashes = currentHashes.Keys.Except(previousHashes.Keys);
                foreach (var hash in newItemHashes)
                {
                    var item = currentHashes[hash];
                    changes.Add(new ChangeRow
                    {
                        ChangeType = "NEW",
                        Publink = item.Publink ?? string.Empty,
                        Brand = item.Brand ?? string.Empty,
                        Position = item.Position ?? string.Empty,
                        ChangeFlags = null,
                        ChangedColumns = null,
                        Importance = 1
                    });
                }

                // Find REMOVED items
                var removedItems = previousHashes.Keys.Except(currentHashes.Keys);
                foreach (var hash in removedItems)
                {
                    var item = previousHashes[hash];
                    changes.Add(new ChangeRow
                    {
                        ChangeType = "REMOVED",
                        Publink = item.Publink ?? string.Empty,
                        Brand = item.Brand ?? string.Empty,
                        Position = item.Position ?? string.Empty,
                        ChangeFlags = null,
                        ChangedColumns = null,
                        Importance = 1
                    });
                }

                // Find CHANGED items
                var commonHashes = currentHashes.Keys.Intersect(previousHashes.Keys);
                foreach (var hash in commonHashes)
                {
                    var current = currentHashes[hash];
                    var previous = previousHashes[hash];

                    if (current.ContentHash != previous.ContentHash)
                    {
                        var changedColumns = BuildChangedColumns(current, previous);
                        var changeFlags = BuildChangeFlags(changedColumns);
                        var importance = CalculateImportance(changedColumns);

                        changes.Add(new ChangeRow
                        {
                            ChangeType = "CHANGED",
                            Publink = current.Publink ?? string.Empty,
                            Brand = current.Brand ?? string.Empty,
                            Position = current.Position ?? string.Empty,
                            ChangeFlags = changeFlags,
                            ChangedColumns = changedColumns,
                            Importance = importance
                        });
                    }
                }

                // Save changes to database (remove old and insert new)
                await _context.CpdChanges
                    .Where(x => x.DateKey == dateKey)
                    .ExecuteDeleteAsync(ct);

                var changeEntities = changes.Select(x => new CpdChange
                {
                    DateKey = dateKey,
                    PreviousDate = previousDate,
                    BusinessKeyHash = CalculateBusinessKeyHash(x.Publink, x.Brand, x.Position),
                    ChangeType = x.ChangeType,
                    ChangeFlags = x.ChangeFlags,
                    ChangedColumnsJson = x.ChangedColumns != null ? JsonSerializer.Serialize(x.ChangedColumns) : null,
                    Importance = x.Importance,
                    CreatedAt = DateTime.UtcNow
                }).ToList();

                _context.CpdChanges.AddRange(changeEntities);
                await _context.SaveChangesAsync(ct);

                response.Data = new ChangesResponse
                {
                    DateKey = dateKey,
                    PreviousDate = previousDate,
                    NewCount = changes.Count(x => x.ChangeType == "NEW"),
                    RemovedCount = changes.Count(x => x.ChangeType == "REMOVED"),
                    ChangedCount = changes.Count(x => x.ChangeType == "CHANGED"),
                    Items = changes
                };
                response.Message = string.Empty;
                response.Total = changes.Count;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error building diff for {DateKey}", dateKey);
                
                response.Message = "An error occurred while building diff";
            }
            
            return response;
        }

        public async Task<ResponseHttpBaseList<CpdSummaryItem>> GetSummaryAsync(DateOnly from, DateOnly to, CancellationToken ct = default)
        {
            var response = new ResponseHttpBaseList<CpdSummaryItem>();
            
            try
            {
                var summary = await _context.CpdChanges
                    .Where(x => x.DateKey >= from && x.DateKey <= to)
                    .GroupBy(x => x.DateKey)
                    .Select(g => new CpdSummaryItem
                    {
                        DateKey = g.Key,
                        New = g.Count(x => x.ChangeType == "NEW"),
                        Removed = g.Count(x => x.ChangeType == "REMOVED"),
                        Changed = g.Count(x => x.ChangeType == "CHANGED")
                    })
                    .OrderBy(x => x.DateKey)
                    .ToListAsync(ct);

                response.Data = summary;
                
                response.Message = string.Empty;
                response.Total = summary.Count;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting summary from {From} to {To}", from, to);
                response.Message = "An error occurred while retrieving summary";
            }
            
            return response;
        }

        public async Task<ResponseHttpBase<CpdReportResponse>> GetReportAsync(DateOnly from, DateOnly to, CancellationToken ct = default)
        {
            var response = new ResponseHttpBase<CpdReportResponse>();
            
            try
            {
                // Get all changes in date range
                var changes = await _context.CpdChanges
                    .Where(x => x.DateKey >= from && x.DateKey <= to)
                    .ToListAsync(ct);

                // Get all items in date range for total count
                var totalItems = await _context.CpdDailies
                    .Where(x => x.DateKey >= from && x.DateKey <= to)
                    .CountAsync(ct);

                // Calculate summary statistics
                var totalChanges = changes.Count;
                var newItems = changes.Count(x => x.ChangeType == "NEW");
                var deletedItems = changes.Count(x => x.ChangeType == "REMOVED");
                var changedItems = changes.Count(x => x.ChangeType == "CHANGED");

                // Group changes by type
                var changesByType = changes
                    .GroupBy(x => x.ChangeType)
                    .Select(g => new CpdChangeTypeItem
                    {
                        ChangeType = g.Key,
                        Count = g.Count(),
                        Percentage = totalChanges > 0 ? (double)g.Count() / totalChanges * 100 : 0
                    })
                    .OrderByDescending(x => x.Count)
                    .ToList();

                // Group changes by PIC (join with cpd_dailies to get actual PIC)
                // Only join with daily records in the same date range to avoid duplicates
                var dailyRecordsInRange = await _context.CpdDailies
                    .Where(x => x.DateKey >= from && x.DateKey <= to)
                    .ToListAsync(ct);

                var changesByPic = changes
                    .Join(dailyRecordsInRange,
                        change => change.BusinessKeyHash,
                        daily => daily.BusinessKeyHash,
                        (change, daily) => new { Change = change, Daily = daily })
                    .GroupBy(x => x.Daily.Pic ?? "Unknown")
                    .Select(g => new CpdPicItem
                    {
                        Pic = g.Key,
                        Count = g.Select(x => x.Change.Id).Distinct().Count(), // Count unique changes only
                        Percentage = totalChanges > 0 ? (double)g.Select(x => x.Change.Id).Distinct().Count() / totalChanges * 100 : 0
                    })
                    .OrderByDescending(x => x.Count)
                    .ToList();

                // Create detailed breakdowns
                var changeTypeDetails = changesByType.Select(x => new CpdChangeTypeDetail
                {
                    ChangeType = x.ChangeType,
                    Quantity = x.Count,
                    Percentage = x.Percentage
                }).ToList();

                var picDetails = changesByPic.Select(x => new CpdPicDetail
                {
                    Pic = x.Pic,
                    ChangeCount = x.Count,
                    Percentage = x.Percentage
                }).ToList();

                response.Data = new CpdReportResponse
                {
                    SummaryStats = new CpdSummaryStats
                    {
                        TotalItems = totalItems,
                        TotalChanges = totalChanges,
                        NewItems = newItems,
                        DeletedItems = deletedItems
                    },
                    ChangesByType = changesByType,
                    ChangesByPic = changesByPic,
                    ChangeTypeDetails = changeTypeDetails,
                    PicDetails = picDetails
                };

                response.Message = string.Empty;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting report from {From} to {To}", from, to);
                response.Message = "An error occurred while retrieving report";
            }
            
            return response;
        }


        public async Task<ResponseHttpBaseList<CpdDaily>> GetItemsAsync(DateOnly fromDate, DateOnly toDate, string? pic = null, string? brand = null, string? position = null, int skip = 0, int take = 20, CancellationToken ct = default)
        {
            var response = new ResponseHttpBaseList<CpdDaily>();
            
            try
            {
                var query = _context.CpdDailies.Where(x => x.DateKey >= fromDate && x.DateKey <= toDate);

                if (!string.IsNullOrWhiteSpace(pic))
                    query = query.Where(x => x.Pic == pic);

                if (!string.IsNullOrWhiteSpace(brand))
                    query = query.Where(x => x.Brand == brand);

                if (!string.IsNullOrWhiteSpace(position))
                    query = query.Where(x => x.Position == position);

                // Get total count for pagination
                var totalCount = await query.CountAsync(ct);

                var items = await query
                    .OrderBy(x => x.DateKey)
                    .ThenBy(x => x.Brand)
                    .ThenBy(x => x.Pic)
                    .Skip(skip)
                    .Take(take)
                    .ToListAsync(ct);

                response.Data = items;
                response.Message = string.Empty; 
                response.Total = totalCount;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting items for date range {FromDate} to {ToDate}", fromDate, toDate);
                response.Message = "An error occurred while retrieving items";
            }
            
            return response;
        }

        public async Task<ResponseHttpBase<ChangesResponse>> GetChangesAsync(DateOnly fromDate, DateOnly toDate, string? changeType = null, string? importance = null, string? businessKeyHash = null, CancellationToken ct = default)
        {
            var response = new ResponseHttpBase<ChangesResponse>();
            
            try
            {
                var query = _context.CpdChanges.Where(x => x.DateKey >= fromDate && x.DateKey <= toDate);

                if (!string.IsNullOrWhiteSpace(changeType))
                    query = query.Where(x => x.ChangeType == changeType.ToUpper());

                if (!string.IsNullOrWhiteSpace(importance) && int.TryParse(importance, out var importanceValue))
                    query = query.Where(x => x.Importance == importanceValue);

                if (!string.IsNullOrWhiteSpace(businessKeyHash))
                    query = query.Where(x => x.BusinessKeyHash.Contains(businessKeyHash));

                var changes = await query
                    .OrderBy(x => x.DateKey)
                    .ThenBy(x => x.ChangeType)
                    .ThenBy(x => x.Importance)
                    .ThenBy(x => x.BusinessKeyHash)
                    .ToListAsync(ct);

                // Get daily records for the changes to extract actual data
                var dailyRecordsForChanges = await _context.CpdDailies
                    .Where(d => changes.Select(c => c.BusinessKeyHash).Contains(d.BusinessKeyHash))
                    .ToListAsync(ct);

                var result = changes.Select(x => 
                {
                    var dailyRecord = dailyRecordsForChanges.FirstOrDefault(d => d.BusinessKeyHash == x.BusinessKeyHash);
                    return new ChangeRow
                    {
                        ChangeType = x.ChangeType,
                        Publink = dailyRecord?.Publink ?? "N/A",
                        Brand = dailyRecord?.Brand ?? "N/A",
                        Position = dailyRecord?.Position ?? "N/A",
                        ChangeFlags = x.ChangeFlags,
                        ChangedColumns = !string.IsNullOrEmpty(x.ChangedColumnsJson) 
                            ? System.Text.Json.JsonSerializer.Deserialize<object>(x.ChangedColumnsJson) 
                            : null,
                        Importance = x.Importance
                    };
                }).ToList();

                response.Data = new ChangesResponse
                {
                    DateKey = fromDate,
                    PreviousDate = fromDate.AddDays(-1),
                    NewCount = changes.Count(x => x.ChangeType == "NEW"),
                    RemovedCount = changes.Count(x => x.ChangeType == "REMOVED"),
                    ChangedCount = changes.Count(x => x.ChangeType == "CHANGED"),
                    Items = result
                };
                response.Message = string.Empty;
                response.Total = result.Count;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting changes for date range {FromDate} to {ToDate}", fromDate, toDate);
                response.Message = "An error occurred while retrieving changes";
            }
            
            return response;
        }

        public async Task<ResponseHttpBase<ChangesResponse>> GetChangeDetailsAsync(DateOnly dateKey, string? changeType = null, CancellationToken ct = default)
        {
            var response = new ResponseHttpBase<ChangesResponse>();
            
            try
            {
                var query = _context.CpdChanges.Where(x => x.DateKey == dateKey);

                if (!string.IsNullOrWhiteSpace(changeType))
                    query = query.Where(x => x.ChangeType == changeType.ToUpper());

                var changes = await query
                    .OrderBy(x => x.ChangeType)
                    .ThenBy(x => x.Importance)
                    .ThenBy(x => x.BusinessKeyHash)
                    .ToListAsync(ct);

                // Get daily records for the changes to extract actual data
                var dailyRecordsForChanges = await _context.CpdDailies
                    .Where(d => changes.Select(c => c.BusinessKeyHash).Contains(d.BusinessKeyHash))
                    .ToListAsync(ct);

                var result = changes.Select(x => 
                {
                    var dailyRecord = dailyRecordsForChanges.FirstOrDefault(d => d.BusinessKeyHash == x.BusinessKeyHash);
                    return new ChangeRow
                    {
                        ChangeType = x.ChangeType,
                        Publink = dailyRecord?.Publink ?? "N/A",
                        Brand = dailyRecord?.Brand ?? "N/A",
                        Position = dailyRecord?.Position ?? "N/A",
                        ChangeFlags = x.ChangeFlags,
                        ChangedColumns = !string.IsNullOrEmpty(x.ChangedColumnsJson) 
                            ? System.Text.Json.JsonSerializer.Deserialize<object>(x.ChangedColumnsJson) 
                            : null,
                        Importance = x.Importance
                    };
                }).ToList();

                response.Data = new ChangesResponse
                {
                    DateKey = dateKey,
                    PreviousDate = changes.FirstOrDefault()?.PreviousDate ?? default,
                    NewCount = changes.Count(x => x.ChangeType == "NEW"),
                    RemovedCount = changes.Count(x => x.ChangeType == "REMOVED"),
                    ChangedCount = changes.Count(x => x.ChangeType == "CHANGED"),
                    Items = result
                };
                response.Message = string.Empty;
                response.Total = result.Count;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting change details for {DateKey}", dateKey);
                
                response.Message = "An error occurred while retrieving change details";
            }
            
            return response;
        }


        private List<CpdExcelRow> ParseExcelRows(ExcelWorksheet worksheet)
        {
            var rows = new List<CpdExcelRow>();
            var rowCount = worksheet.Dimension?.Rows ?? 0;

            // Skip header row (assuming first row is header)
            for (int row = 2; row <= rowCount; row++)
            {
                try
                {
                    var excelRow = new CpdExcelRow
                    {
                        Pic = worksheet.Cells[row, 1].Text?.Trim(),
                        Publink = worksheet.Cells[row, 2].Text?.Trim(),
                        Brand = worksheet.Cells[row, 3].Text?.Trim(),
                        Position = worksheet.Cells[row, 4].Text?.Trim(),
                        OriginalLink = worksheet.Cells[row, 5].Text?.Trim(),
                        ShortLink = worksheet.Cells[row, 6].Text?.Trim(),
                        FolderBanner = worksheet.Cells[row, 7].Text?.Trim(),
                        FileNameBanner = worksheet.Cells[row, 8].Text?.Trim(),
                        XpathLive = worksheet.Cells[row, 9].Text?.Trim(),
                        Dimension = worksheet.Cells[row, 10].Text?.Trim(),
                        ShortlinkCheck = worksheet.Cells[row, 11].Text?.Trim(),
                        Status = worksheet.Cells[row, 12].Text?.Trim(),
                        AltStatus = worksheet.Cells[row, 13].Text?.Trim(),
                        TitleStatus = worksheet.Cells[row, 14].Text?.Trim(),
                        BannerCheckNote = worksheet.Cells[row, 15].Text?.Trim()
                    };

                    // Skip empty rows
                    if (string.IsNullOrWhiteSpace(excelRow.Publink) && 
                        string.IsNullOrWhiteSpace(excelRow.Brand) && 
                        string.IsNullOrWhiteSpace(excelRow.Position))
                        continue;

                    rows.Add(excelRow);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Error parsing row {RowNumber}", row);
                }
            }

            return rows;
        }

        private string CalculateBusinessKeyHash(string? publink, string? brand, string? position)
        {
            var combined = $"{publink?.Trim() ?? ""}|{brand?.Trim() ?? ""}|{position?.Trim() ?? ""}";
            var normalized = combined.ToLowerInvariant();
            return ComputeSha256Hash(normalized);
        }

        private string CalculateContentHash(CpdExcelRow row)
        {
            var combined = string.Join("|", 
                row.OriginalLink?.Trim() ?? "",
                row.ShortLink?.Trim() ?? "",
                row.FileNameBanner?.Trim() ?? "",
                row.Dimension?.Trim() ?? "",
                row.XpathLive?.Trim() ?? "",
                row.Status?.Trim() ?? "",
                row.AltStatus?.Trim() ?? "",
                row.TitleStatus?.Trim() ?? "",
                row.BannerCheckNote?.Trim() ?? ""
            );
            var normalized = combined.ToLowerInvariant();
            return ComputeSha256Hash(normalized);
        }

        private string ComputeSha256Hash(string input)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(input);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToHexString(hash).ToLowerInvariant();
        }

        private object BuildChangedColumns(CpdDaily current, CpdDaily previous)
        {
            var changes = new Dictionary<string, object>();

            if (current.OriginalLink != previous.OriginalLink)
                changes["OriginalLink"] = new { old = previous.OriginalLink, @new = current.OriginalLink };

            if (current.ShortLink != previous.ShortLink)
                changes["ShortLink"] = new { old = previous.ShortLink, @new = current.ShortLink };

            if (current.FileNameBanner != previous.FileNameBanner)
                changes["FileNameBanner"] = new { old = previous.FileNameBanner, @new = current.FileNameBanner };

            if (current.Dimension != previous.Dimension)
                changes["Dimension"] = new { old = previous.Dimension, @new = current.Dimension };

            if (current.XpathLive != previous.XpathLive)
                changes["XpathLive"] = new { old = previous.XpathLive, @new = current.XpathLive };

            if (current.Status != previous.Status)
                changes["Status"] = new { old = previous.Status, @new = current.Status };

            if (current.AltStatus != previous.AltStatus)
                changes["AltStatus"] = new { old = previous.AltStatus, @new = current.AltStatus };

            if (current.TitleStatus != previous.TitleStatus)
                changes["TitleStatus"] = new { old = previous.TitleStatus, @new = current.TitleStatus };

            if (current.BannerCheckNote != previous.BannerCheckNote)
                changes["BannerCheckNote"] = new { old = previous.BannerCheckNote, @new = current.BannerCheckNote };

            return changes;
        }

        private string? BuildChangeFlags(object changedColumns)
        {
            if (changedColumns is not Dictionary<string, object> changes)
                return null;

            var flags = new List<string>();

            if (changes.ContainsKey("OriginalLink")) flags.Add("ORIGINAL_LINK");
            if (changes.ContainsKey("ShortLink")) flags.Add("SHORT_LINK");
            if (changes.ContainsKey("FileNameBanner")) flags.Add("FILE_NAME_BANNER");
            if (changes.ContainsKey("Dimension")) flags.Add("DIMENSION");
            if (changes.ContainsKey("XpathLive")) flags.Add("XPATH");
            if (changes.ContainsKey("Status")) flags.Add("STATUS");
            if (changes.ContainsKey("AltStatus")) flags.Add("ALT");
            if (changes.ContainsKey("TitleStatus")) flags.Add("TITLE");
            if (changes.ContainsKey("BannerCheckNote")) flags.Add("BANNER_NOTE");

            return flags.Count > 0 ? string.Join(",", flags) : null;
        }

        private int CalculateImportance(object changedColumns)
        {
            if (changedColumns is not Dictionary<string, object> changes)
                return 1;

            // Rule: OriginalLink/ShortLink → 3; banner/dimension → 2; còn lại → 1
            if (changes.ContainsKey("OriginalLink") || changes.ContainsKey("ShortLink"))
                return 3;

            if (changes.ContainsKey("FileNameBanner") || changes.ContainsKey("Dimension"))
                return 2;

            return 1;
        }

        private class CpdExcelRow
        {
            public string? Pic { get; set; }
            public string? Publink { get; set; }
            public string? Brand { get; set; }
            public string? Position { get; set; }
            public string? OriginalLink { get; set; }
            public string? ShortLink { get; set; }
            public string? FolderBanner { get; set; }
            public string? FileNameBanner { get; set; }
            public string? XpathLive { get; set; }
            public string? Dimension { get; set; }
            public string? ShortlinkCheck { get; set; }
            public string? Status { get; set; }
            public string? AltStatus { get; set; }
            public string? TitleStatus { get; set; }
            public string? BannerCheckNote { get; set; }
        }
    }
}

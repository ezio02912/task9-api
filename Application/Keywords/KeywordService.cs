using Contract.Base;
using Contract.Keywords;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.Keywords;
using SqlServ4r.Repository.Brands;
using Volo.Abp.DependencyInjection;
using OfficeOpenXml;
using SqlServ4r.Repository.Users;

namespace Application.Keywords
{
    public class KeywordService : ServiceBase, IKeywordService, ITransientDependency
    {
        private readonly KeywordRepository _keywordRepository;
        private readonly BrandRepository _brandRepository;
        private readonly UserKeywordSelectionRepository _uksRepository;
        private readonly UserRepository _userRepository;
        private readonly KeywordMonthlyMetricRepository _kmmRepository;

        public KeywordService(KeywordRepository keywordRepository, BrandRepository brandRepository, UserKeywordSelectionRepository uksRepository, UserRepository userRepository, KeywordMonthlyMetricRepository kmmRepository)
        {
            _keywordRepository = keywordRepository;
            _brandRepository = brandRepository;
            _uksRepository = uksRepository;
            _userRepository = userRepository;
            _kmmRepository = kmmRepository;
        }

        public async Task<ResponseHttpBaseList<KeywordDto>> GetListAsync(KeywordFilterDto filter)
        {
            var res = new ResponseHttpBaseList<KeywordDto>();
            try
            {
                var query = _keywordRepository.GetQueryable().AsQueryable();

                if (filter.BrandIds != null && filter.BrandIds.Any())
                    query = query.Where(x => filter.BrandIds.Contains(x.BrandId));
                if (!string.IsNullOrWhiteSpace(filter.KeywordText))
                    query = query.Where(x => x.KeywordText.Contains(filter.KeywordText));

                // Apply OnlyWithUsers filter
                if (filter.OnlyWithUsers == true)
                {
                    var keywordsWithUsers = await _uksRepository.GetQueryable()
                        .Where(uks => uks.IsActive)
                        .Select(uks => uks.KeywordId)
                        .Distinct()
                        .ToListAsync();
                    
                    query = query.Where(x => keywordsWithUsers.Contains(x.Id));
                }

                // Apply UserId filter
                if (filter.UserId.HasValue)
                {
                    var keywordsByUser = await _uksRepository.GetQueryable()
                        .Where(uks => uks.IsActive && uks.UserId == filter.UserId.Value)
                        .Select(uks => uks.KeywordId)
                        .Distinct()
                        .ToListAsync();
                    
                    query = query.Where(x => keywordsByUser.Contains(x.Id));
                }

                var total = await query.CountAsync();
                var items = await query
                    .OrderByDescending(x => x.Id)
                    .Skip(filter.Skip)
                    .Take(filter.Take)
                    .Select(x => new KeywordDto
                    {
                        Id = x.Id,
                        BrandId = x.BrandId,
                        KeywordText = x.KeywordText,
                        IsActive = x.IsActive
                    })
                    .ToListAsync();

                res.Data = items;
                res.Total = (int)total;
                return res;
            }
            catch (Exception ex)
            {
                res.Status = false;
                res.Message = ex.Message;
                return res;
            }
        }

        public async Task<ResponseHttpBaseList<KeywordWithUserCountDto>> GetListWithUserCountAsync(KeywordFilterDto filter)
        {
            var res = new ResponseHttpBaseList<KeywordWithUserCountDto>();
            try
            {
                var query = _keywordRepository.GetQueryable()
                    .Join(_brandRepository.GetQueryable(),
                        k => k.BrandId,
                        b => b.Id,
                        (k, b) => new { Keyword = k, Brand = b })
                    .AsQueryable();

                if (filter.BrandIds != null && filter.BrandIds.Any())
                    query = query.Where(x => filter.BrandIds.Contains(x.Keyword.BrandId));
                if (!string.IsNullOrWhiteSpace(filter.KeywordText))
                    query = query.Where(x => x.Keyword.KeywordText.Contains(filter.KeywordText));

                // Apply OnlyWithUsers filter at database level
                if (filter.OnlyWithUsers == true)
                {
                    var keywordsWithUsers = await _uksRepository.GetQueryable()
                        .Where(uks => uks.IsActive)
                        .Select(uks => uks.KeywordId)
                        .Distinct()
                        .ToListAsync();
                    
                    query = query.Where(x => keywordsWithUsers.Contains(x.Keyword.Id));
                }

                // Apply UserId filter
                if (filter.UserId.HasValue)
                {
                    var keywordsByUser = await _uksRepository.GetQueryable()
                        .Where(uks => uks.IsActive && uks.UserId == filter.UserId.Value)
                        .Select(uks => uks.KeywordId)
                        .Distinct()
                        .ToListAsync();
                    
                    query = query.Where(x => keywordsByUser.Contains(x.Keyword.Id));
                }

                var total = await query.CountAsync();
                var keywordData = await query
                    .OrderByDescending(x => x.Keyword.Id)
                    .Skip(filter.Skip)
                    .Take(filter.Take)
                    .Select(x => new { x.Keyword, x.Brand })
                    .ToListAsync();

                var keywordIds = keywordData.Select(x => x.Keyword.Id).ToList();
                
                // Get user selections with user names
                var userSelections = await _uksRepository.GetQueryable()
                    .Where(uks => uks.IsActive && keywordIds.Contains(uks.KeywordId))
                    .Join(_userRepository.GetQueryable(),
                        uks => uks.UserId,
                        u => u.Id,
                        (uks, u) => new { uks.KeywordId, UserName = $"{u.LastName} {u.FirstName}".Trim() })
                    .GroupBy(x => x.KeywordId)
                    .ToDictionaryAsync(g => g.Key, g => g.Select(x => x.UserName).ToList());

                // Get monthly volumes
                var monthlyVolumes = await _kmmRepository.GetQueryable()
                    .Where(kmm => keywordIds.Contains(kmm.KeywordId))
                    .GroupBy(kmm => kmm.KeywordId)
                    .ToDictionaryAsync(g => g.Key, g => g.Select(kmm => new MonthlyVolumeDto
                    {
                        YearMonth = kmm.YearMonth,
                        SearchVolume = kmm.SearchVol
                    }).OrderBy(v => v.YearMonth).ToList());

                var items = keywordData.Select(x => new KeywordWithUserCountDto
                {
                    Id = x.Keyword.Id,
                    BrandId = x.Keyword.BrandId,
                    KeywordText = x.Keyword.KeywordText,
                    IsActive = x.Keyword.IsActive,
                    BrandName = x.Brand.Name,
                    UserCount = userSelections.ContainsKey(x.Keyword.Id) ? userSelections[x.Keyword.Id].Count : 0,
                    UserNames = userSelections.ContainsKey(x.Keyword.Id) ? userSelections[x.Keyword.Id] : new List<string>(),
                    MonthlyVolumes = monthlyVolumes.ContainsKey(x.Keyword.Id) ? monthlyVolumes[x.Keyword.Id] : new List<MonthlyVolumeDto>()
                }).ToList();

                res.Data = items;
                res.Total = (int)total;
                return res;
            }
            catch (Exception ex)
            {
                res.Status = false;
                res.Message = ex.Message;
                return res;
            }
        }

        public async Task<ResponseHttpBase<KeywordDto>> GetByIdAsync(long id)
        {
            var res = new ResponseHttpBase<KeywordDto>();
            var entity = await _keywordRepository.FirstOrDefaultAsync(x => x.Id == id);
            if (entity == null)
            {
                res.Status = false;
                res.Message = "Not found";
                return res;
            }

            res.Data = new KeywordDto
            {
                Id = entity.Id,
                BrandId = entity.BrandId,
                KeywordText = entity.KeywordText,
                IsActive = entity.IsActive
            };
            return res;
        }

        public async Task<ResponseHttpBase<KeywordDto>> CreateAsync(CreateUpdateKeywordDto input)
        {
            var res = new ResponseHttpBase<KeywordDto>();
            try
            {
                // Unique(BrandId, KeywordText) - exact match including spaces
                var existed = await _keywordRepository.AnyAsync(x => x.BrandId == input.BrandId && x.KeywordText == input.KeywordText);
                if (existed)
                {
                    res.Status = false;
                    res.Message = "Keyword này đã tồn tại cho brand này";
                    return res;
                }

                var entity = new Domain.Keywords.Keyword
                {
                    BrandId = input.BrandId,
                    KeywordText = input.KeywordText,
                    IsActive = input.IsActive,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                await _keywordRepository.AddAsync(entity);

                res.Data = new KeywordDto
                {
                    Id = entity.Id,
                    BrandId = entity.BrandId,
                    KeywordText = entity.KeywordText,
                    IsActive = entity.IsActive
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

        public async Task<ResponseHttpBase<KeywordDto>> UpdateAsync(long id, CreateUpdateKeywordDto input)
        {
            var res = new ResponseHttpBase<KeywordDto>();
            try
            {
                var entity = await _keywordRepository.FirstOrDefaultAsync(x => x.Id == id);
                if (entity == null)
                {
                    res.Status = false;
                    res.Message = "Not found";
                    return res;
                }

                var existed = await _keywordRepository.AnyAsync(x => x.Id != id && x.BrandId == input.BrandId && x.KeywordText == input.KeywordText);
                if (existed)
                {
                    res.Status = false;
                    res.Message = "Keyword này đã tồn tại cho brand này";
                    return res;
                }

                entity.BrandId = input.BrandId;
                entity.KeywordText = input.KeywordText;
                entity.IsActive = input.IsActive;
                entity.UpdatedAt = DateTime.UtcNow;
                await _keywordRepository.UpdateAsync(entity);

                res.Data = new KeywordDto
                {
                    Id = entity.Id,
                    BrandId = entity.BrandId,
                    KeywordText = entity.KeywordText,
                    IsActive = entity.IsActive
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

        public async Task<ResponseHttpBaseBool> DeleteAsync(long id)
        {
            var res = new ResponseHttpBaseBool();
            try
            {
                var entity = await _keywordRepository.FirstOrDefaultAsync(x => x.Id == id);
                if (entity == null)
                {
                    res.Status = false;
                    res.Message = "Not found";
                    return res;
                }
                _keywordRepository.Remove(entity);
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
                var brands = await _brandRepository.GetListAsync(null);
                var existingKeywords = await _keywordRepository.GetListAsync(null);
                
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

                var keywords = new List<Domain.Keywords.Keyword>();
                
                // Main logic import file 
                int row = 2; // Start from row 2
                var endRow = worksheet.Dimension.End.Row;

                while (row <= endRow)
                {
                    var keywordText = worksheet.Cells[row, 1].Value?.ToString()?.Trim() ?? string.Empty;
                    var brandName = worksheet.Cells[row, 2].Value?.ToString()?.Trim() ?? string.Empty;
                    
                    if (string.IsNullOrEmpty(keywordText) || string.IsNullOrEmpty(brandName))
                    {
                        row++;
                        continue;
                    }

                    var brandId = brands.FirstOrDefault(x => x.Name.Equals(brandName, StringComparison.OrdinalIgnoreCase))?.Id ?? 0;
                    if (brandId == 0)
                    {
                        throw new Exception($"Không tìm thấy brand '{brandName}' tại dòng {row}");
                    }

                    // Check if keyword already exists for this brand (exact match including spaces)
                    if (existingKeywords.Any(x => x.BrandId == brandId && x.KeywordText == keywordText) 
                        || keywords.Any(x => x.BrandId == brandId && x.KeywordText == keywordText))
                    {
                        row++;
                        continue; // Skip if exists
                    }

                    keywords.Add(new Domain.Keywords.Keyword
                    {
                        BrandId = brandId,
                        KeywordText = keywordText,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    });
                    row++;
                }

                if (keywords.Any())
                {
                    await _keywordRepository.AddRangeAsync(keywords);
                }

                return new ResponseHttpBaseBool
                {
                    Status = true,
                    Message = $"Import thành công {keywords.Count} keyword(s). Bỏ qua các keyword đã tồn tại."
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



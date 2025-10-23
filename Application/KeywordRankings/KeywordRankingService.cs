using System.Globalization;
using Application.Groups;
using Contract.Base;
using Contract.KeywordRankings;
using Core.Enum;
using Core.Extension;
using Domain.KeywordRankings;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.KeywordRankings;
using Volo.Abp.DependencyInjection;
using OfficeOpenXml;
using SqlServ4r.Repository.Brands;
using SqlServ4r.Repository.GroupKeywords;
using SqlServ4r.Repository.Groups;
using SqlServ4r.Repository.PicDomainAssignments;
using System.Linq;
using Domain.AppConfigs;
using SqlServ4r.Repository.AppConfigs;

namespace Application.KeywordRankings
{
    public class KeywordRankingService : ServiceBase, IKeywordRankingService,ITransientDependency
    {
        private readonly AppConfigRepository _appConfigRepository;
        private readonly KeywordRankingRepository _keywordRankingRepository;
        private readonly PicDomainAssignmentRepository _picDomainAssignmentRepository;
        private readonly GroupKeywordRepository _groupKeywordRepository;
        private readonly BrandRepository _brandRepository;
        public KeywordRankingService(KeywordRankingRepository keywordRankingRepository, PicDomainAssignmentRepository picDomainAssignmentRepository, GroupKeywordRepository groupKeywordRepository, BrandRepository brandRepository,  AppConfigRepository appConfigRepository) => 
        (_keywordRankingRepository, _picDomainAssignmentRepository, _groupKeywordRepository,  _brandRepository,_appConfigRepository) = (keywordRankingRepository, picDomainAssignmentRepository, groupKeywordRepository, brandRepository, appConfigRepository);
        
        public async Task<ResponseHttpBaseList<KeywordRankingDto>> GetListAsync(KeywordRankingFilter filter)
        {
            var dataList = new ResponseHttpBaseList<KeywordRankingDto>();
            try
            {
                var query = _keywordRankingRepository.GetQueryable()
                    .WhereIf(!string.IsNullOrEmpty(filter.Domain), x => x.Domain.Contains(filter.Domain));
                   
                
                dataList.Total = await query.CountAsync();
                dataList.Data = await query
                    .OrderBy(x=>x.RankingDate)
                    .Skip(filter.Skip)
                    .Take(filter.Take)
                    .Select(x => new KeywordRankingDto
                    {
                        Id = x.Id,
                        Domain = x.Domain,
                        Volume1 = x.Volume1,
                        Volume2 = x.Volume2,
                        Keyword = x.Keyword,
                        Rank =  x.Rank,
                        RankingDate = x.RankingDate,
                    })
                    .ToListAsync();
               
                return dataList;
            }
            catch (Exception ex)
            {
                dataList.Message = ex.Message;
                return dataList;
            }
        }

        public async Task<ResponseHttpBaseList<KeywordRankingWithPicDto>> GetListWithPicAsync(KeywordRankingFilter filter)
        {
            var dataList = new ResponseHttpBaseList<KeywordRankingWithPicDto>();
            try
            {
                var today = DateTime.Today;
                
                var query = from k in _keywordRankingRepository.GetQueryable()
                            join p in _picDomainAssignmentRepository.GetQueryable()
                            on new { Domain = k.Domain, IsActive = true } equals new { Domain = p.Domain, IsActive = true }
                            where (k.RankingDate >= p.StartDate && (p.EndDate == null || k.RankingDate <= p.EndDate))
                            && (string.IsNullOrEmpty(filter.PicName) ? true : p.PicName.ToLower().Contains(filter.PicName.ToLower()))
                            && (string.IsNullOrEmpty(filter.Keyword) ? true : k.Keyword.ToLower().Contains(filter.Keyword.ToLower()))
                            && (string.IsNullOrEmpty(filter.Domain) ? true : k.Domain.ToLower().Contains(filter.Domain.ToLower()))
                            select new KeywordRankingWithPicDto
                            {
                                Domain = k.Domain,
                                PicName = p.PicName,
                                Keyword = k.Keyword,
                                Rank = k.Rank,
                                Volume1 = k.Volume1,
                                Volume2 = k.Volume2,
                                RankingDate = k.RankingDate
                            };

                if (!string.IsNullOrEmpty(filter.Domain))
                {
                    query = query.Where(x => x.Domain.Contains(filter.Domain));
                }
                
                dataList.Total = await query.CountAsync();
                dataList.Data = await query
                    .OrderBy(x => x.RankingDate)
                    .Skip(filter.Skip)
                    .Take(filter.Take)
                    .ToListAsync();
               
                return dataList;
            }
            catch (Exception ex)
            {
                dataList.Message = ex.Message;
                return dataList;
            }
        }

        public async Task<ResponseHttpBase<KeywordRankingReportResponseDto>> GetReportRankingAsync(KeywordRankingFilter filter)
        {
            var response = new ResponseHttpBase<KeywordRankingReportResponseDto>
            {
                Data = new KeywordRankingReportResponseDto()
            };
            
            try
            {
                var query = from k in _keywordRankingRepository.GetQueryable().Where(k=> 
                                 (filter.ReportDateType == ReportDateType.Month ? 
                                          (k.RankingDate >= filter.FromDate && k.RankingDate <= filter.ToDate) : 
                                                k.RankingDate.Year == filter.FromDate.Value.Year)
                            &&   (string.IsNullOrEmpty(filter.Group) || (!string.IsNullOrEmpty(k.Group) && k.Group.ToLower().Contains(filter.Group.ToLower())))
                            && (filter.GroupNames.Any() ? (k.Group != null && filter.GroupNames.Contains(k.Group)) : true)
                            && (string.IsNullOrEmpty(filter.Brand) || (!string.IsNullOrEmpty(k.Brand) && k.Brand.ToLower().Contains(filter.Brand.ToLower())))
                            && (string.IsNullOrEmpty(filter.Keyword) || (!string.IsNullOrEmpty(k.Keyword) && k.Keyword.ToLower().Contains(filter.Keyword.ToLower())))
                            && (string.IsNullOrEmpty(filter.PicName) || (!string.IsNullOrEmpty(k.PicName) && k.PicName.ToLower().Contains(filter.PicName.ToLower()))))
                              
                              group k by new { 
                                  ResultGroup = filter.ReportType == ReportType.Keyword ? k.Keyword : k.Domain,
                              } into g
                              select new KeywordRankingReportDto
                              {
                                  ResultGroup = g.Key.ResultGroup,
                                  Rank1 = g.Sum(x => x.Rank == 1 ? 1 : 0) ,
                                  Rank2 = g.Sum(x => x.Rank == 2 ? 1 : 0),
                                  Rank3 = g.Sum(x => x.Rank == 3 ? 1 : 0),
                                  Rank4 = g.Sum(x => x.Rank == 4 ? 1 : 0),
                                  Rank5 = g.Sum(x => x.Rank == 5 ? 1 : 0),
                                  Rank6 = g.Sum(x => x.Rank == 6 ? 1 : 0),
                                  Rank7 = g.Sum(x => x.Rank == 7 ? 1 : 0),
                                  Rank8 = g.Sum(x => x.Rank == 8 ? 1 : 0),
                                  Rank9 = g.Sum(x => x.Rank == 9 ? 1 : 0),
                                  Rank10 = g.Sum(x => x.Rank == 10 ? 1 : 0),
                                  Volume2 = g.Max(x => x.Volume2)
                              };

                // Chỉ trả về các kết quả có ít nhất một thứ hạng > 0
                var filteredData = await query

                    .Where(x => (x.Rank1 > 0 || x.Rank2 > 0 || x.Rank3 > 0 || x.Rank4 > 0 || x.Rank5 > 0 || x.Rank6 > 0  || x.Rank7 > 0
                        ||  x.Rank8 > 0 || x.Rank9 > 0 || x.Rank10 > 0)
                        && (
                            filter.LevelSearchVolumne == LevelSearchVolumne.All ? true :
                            filter.LevelSearchVolumne == LevelSearchVolumne.VeryEasy ? (x.Volume2 >= 1 && x.Volume2 <= 100000)  :
                            filter.LevelSearchVolumne == LevelSearchVolumne.Easy ? (x.Volume2 >= 100001 && x.Volume2 <= 500000)  :
                            filter.LevelSearchVolumne == LevelSearchVolumne.Medium ? (x.Volume2 >= 500001 && x.Volume2 <= 1000000) :
                            filter.LevelSearchVolumne == LevelSearchVolumne.Hard ? (x.Volume2 >= 1000001 && x.Volume2 <= 2000000) :
                            filter.LevelSearchVolumne == LevelSearchVolumne.VeryHard ? (x.Volume2 >= 2000001 && x.Volume2 <= 3000000) :
                            filter.LevelSearchVolumne == LevelSearchVolumne.ExtremeHard ? (x.Volume2 >= 3000001 && x.Volume2 <= 5000000) :
                            filter.LevelSearchVolumne == LevelSearchVolumne.HardLevel4 ? (x.Volume2 >= 5000001 && x.Volume2 <= 100000000) : false))
                        .ToListAsync();
                
                // Xử lý dữ liệu: sắp xếp, giới hạn và lọc
                if (filteredData.Any())
                {
                    response.Data.AllData = filteredData;
                    float maxValue = filteredData.Max(x => x.Rank1 + x.Rank2 + x.Rank3 + x.Rank4 + x.Rank5 + x.Rank6 + x.Rank7 + x.Rank8 + x.Rank9 + x.Rank10);
                    response.Data.MaxAxisValue = maxValue > 0 ? maxValue : 10;
                    response.Data.Width = filteredData.Count > 40 ? 18 : (filteredData.Count > 20 && filteredData.Count < 40 ? 25 : 40);
                    response.Data.CalculateStep();
                    
                    // Tối ưu phần tạo Top Data để cải thiện hiệu suất
                    // Thay vì 10 vòng lặp riêng biệt, sử dụng một vòng lặp duy nhất
                    var top1Data = new List<ReportChartPerformanceDetail>();
                    var top2Data = new List<ReportChartPerformanceDetail>();
                    var top3Data = new List<ReportChartPerformanceDetail>();
                    var top4Data = new List<ReportChartPerformanceDetail>();
                    var top5Data = new List<ReportChartPerformanceDetail>();
                    var top6Data = new List<ReportChartPerformanceDetail>();
                    var top7Data = new List<ReportChartPerformanceDetail>();
                    var top8Data = new List<ReportChartPerformanceDetail>();
                    var top9Data = new List<ReportChartPerformanceDetail>();
                    var top10Data = new List<ReportChartPerformanceDetail>();

                    // Chỉ duyệt qua dữ liệu một lần thay vì 10 lần
                    foreach (var item in filteredData)
                    {
                        if (item.Rank1 > 0)
                            top1Data.Add(new ReportChartPerformanceDetail
                            {
                                ResultGroup = item.ResultGroup,
                                Volume = item.Volume2,
                                Rank = item.Rank1
                            });
                            
                        if (item.Rank2 > 0)
                            top2Data.Add(new ReportChartPerformanceDetail
                            {
                                ResultGroup = item.ResultGroup,
                                Volume = item.Volume2,
                                Rank = item.Rank2
                            });
                            
                        if (item.Rank3 > 0)
                            top3Data.Add(new ReportChartPerformanceDetail
                            {
                                ResultGroup = item.ResultGroup,
                                Volume = item.Volume2,
                                Rank = item.Rank3
                            });
                            
                        if (item.Rank4 > 0)
                            top4Data.Add(new ReportChartPerformanceDetail
                            {
                                ResultGroup = item.ResultGroup,
                                Volume = item.Volume2,
                                Rank = item.Rank4
                            });
                            
                        if (item.Rank5 > 0)
                            top5Data.Add(new ReportChartPerformanceDetail
                            {
                                ResultGroup = item.ResultGroup,
                                Volume = item.Volume2,
                                Rank = item.Rank5
                            });
                            
                        if (item.Rank6 > 0)
                            top6Data.Add(new ReportChartPerformanceDetail
                            {
                                ResultGroup = item.ResultGroup,
                                Volume = item.Volume2,
                                Rank = item.Rank6
                            });
                            
                        if (item.Rank7 > 0)
                            top7Data.Add(new ReportChartPerformanceDetail
                            {
                                ResultGroup = item.ResultGroup,
                                Volume = item.Volume2,
                                Rank = item.Rank7
                            });
                            
                        if (item.Rank8 > 0)
                            top8Data.Add(new ReportChartPerformanceDetail
                            {
                                ResultGroup = item.ResultGroup,
                                Volume = item.Volume2,
                                Rank = item.Rank8
                            });
                            
                        if (item.Rank9 > 0)
                            top9Data.Add(new ReportChartPerformanceDetail
                            {
                                ResultGroup = item.ResultGroup,
                                Volume = item.Volume2,
                                Rank = item.Rank9
                            });
                            
                        if (item.Rank10 > 0)
                            top10Data.Add(new ReportChartPerformanceDetail
                            {
                                ResultGroup = item.ResultGroup,
                                Volume = item.Volume2,
                                Rank = item.Rank10
                            });
                    }

                    // Gán các danh sách đã tạo vào response
                    response.Data.Top1Data = top1Data;
                    response.Data.Top2Data = top2Data;
                    response.Data.Top3Data = top3Data;
                    response.Data.Top4Data = top4Data;
                    response.Data.Top5Data = top5Data;
                    response.Data.Top6Data = top6Data;
                    response.Data.Top7Data = top7Data;
                    response.Data.Top8Data = top8Data;
                    response.Data.Top9Data = top9Data;
                    response.Data.Top10Data = top10Data;
                
                    response.Status = true;
                    return response;
                }
                else return response; 
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.Status = false;
                return response;
            }
        }

        
        public async Task<ResponseHttpBaseList<KeywordRankingReportDto>> GetReportRankingByPicAsync(KeywordRankingFilter filter)
        {
            var response = new ResponseHttpBaseList<KeywordRankingReportDto>();
            
            try
            {
                 // Lấy tất cả dữ liệu cần thiết trong một lần query và xử lý trong bộ nhớ
                var allData = await _keywordRankingRepository.GetQueryable()
                    .Where(k => k.RankingDate >= filter.FromDate && k.RankingDate <= filter.ToDate
                          && (string.IsNullOrEmpty(filter.Group) || (!string.IsNullOrEmpty(k.Group) && k.Group.ToLower().Contains(filter.Group.ToLower())))
                          && (filter.GroupNames.Any() ? (k.Group != null && filter.GroupNames.Contains(k.Group)) : true)
                          && (string.IsNullOrEmpty(filter.Brand) || (!string.IsNullOrEmpty(k.Brand) && k.Brand.ToLower().Contains(filter.Brand.ToLower())))
                          && (string.IsNullOrEmpty(filter.Keyword) || (!string.IsNullOrEmpty(k.Keyword) && k.Keyword.ToLower().Contains(filter.Keyword.ToLower())))
                          && (string.IsNullOrEmpty(filter.PicName) || (!string.IsNullOrEmpty(k.PicName) && k.PicName.ToLower().Contains(filter.PicName.ToLower()))))
                    .Select(k => new
                    {
                        k.Keyword,
                        k.Domain,
                        k.PicName,
                        k.Volume2,
                        k.RankingDate,
                        k.Rank
                    })
                    .ToListAsync();

                // Xử lý dữ liệu trong bộ nhớ
                var appConfig = await _appConfigRepository.GetQueryable().FirstOrDefaultAsync();
                var volumePredicate = BuildVolumePredicate(appConfig, filter.LevelSearchVolumne);
                var result = allData
                    // Bước 1: Nhóm theo keyword, domain, picName để tính max volume và đếm số ngày
                    .GroupBy(k => new { k.Keyword, k.Domain, k.PicName })
                    .Select(g => new
                    {
                        g.Key.Keyword,
                        g.Key.Domain,
                        g.Key.PicName,
                        NumDomainDays = g.Select(x => x.RankingDate).Distinct().Count(),
                        Top1 = g.Sum(x => x.Rank == 1 ? 1 : 0),
                        Top2 = g.Sum(x => x.Rank == 2 ? 1 : 0),
                        Top3 = g.Sum(x => x.Rank == 3 ? 1 : 0),
                        Top4 = g.Sum(x => x.Rank == 4 ? 1 : 0),
                        Top5 = g.Sum(x => x.Rank == 5 ? 1 : 0),
                        Top6 = g.Sum(x => x.Rank == 6 ? 1 : 0),
                        Top7 = g.Sum(x => x.Rank == 7 ? 1 : 0),
                        Top8 = g.Sum(x => x.Rank == 8 ? 1 : 0),
                        Top9 = g.Sum(x => x.Rank == 9 ? 1 : 0),
                        Top10 = g.Sum(x => x.Rank == 10 ? 1 : 0),
                        MaxVolume = g.Max(k => k.Volume2),
                        TotalOnTops = g.Count(x => x.Rank > 0)
                    })
                    // Bước 2: Lọc theo LevelSearchVolume (theo AppConfig)
                    .Where(x => volumePredicate(x.MaxVolume))
                    // Bước 3: Nhóm lại theo PicName để tổng hợp
                    .GroupBy(x => new { x.PicName })
                    .Select(g => 
                    {
                        return new KeywordRankingReportDto
                        {
                            ResultGroup = g.Key.PicName,
                            TotalOnTop = g.Sum(x => x.TotalOnTops)
                        };
                    })
                    .OrderByDescending(x => x.TotalOnTop)
                    .ToList();

                // Tính MaxTotalOnTop
                if (result.Any())
                {
                    var maxTotalOnTop = result.Max(x => x.TotalOnTop);
                    foreach (var item in result)
                    {
                        item.MaxTotalOnTop = maxTotalOnTop;
                    }
                }

                response.Data = result;
                response.Status = true;
                return response;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.Status = false;
                return response;
            }
        }

        public async Task<ResponseHttpBase<KeywordSumarySeoReportDto>> GetSummaryReportAsync(KeywordRankingFilter filter)
        {
            var response = new ResponseHttpBase<KeywordSumarySeoReportDto>
            {
                Data = new KeywordSumarySeoReportDto()
            };
            
            try
            {
                // Lấy tất cả dữ liệu cần thiết trong một lần query và xử lý trong bộ nhớ
                var allData = await _keywordRankingRepository.GetQueryable()
                    .Where(k => k.RankingDate >= filter.FromDate && k.RankingDate <= filter.ToDate
                          && (string.IsNullOrEmpty(filter.Group) || (!string.IsNullOrEmpty(k.Group) && k.Group.ToLower().Contains(filter.Group.ToLower())))
                          && (filter.GroupNames.Any() ? (k.Group != null && filter.GroupNames.Contains(k.Group)) : true)
                          && (string.IsNullOrEmpty(filter.Brand) || (!string.IsNullOrEmpty(k.Brand) && k.Brand.ToLower().Contains(filter.Brand.ToLower())))
                          && (string.IsNullOrEmpty(filter.Keyword) || (!string.IsNullOrEmpty(k.Keyword) && k.Keyword.ToLower().Contains(filter.Keyword.ToLower())))
                          && (string.IsNullOrEmpty(filter.PicName) || (!string.IsNullOrEmpty(k.PicName) && k.PicName.ToLower().Contains(filter.PicName.ToLower()))))
                    .Select(k => new
                    {
                        k.Keyword,
                        k.Domain,
                        k.PicName,
                        k.Volume2,
                        k.RankingDate,
                        k.Rank
                    })
                    .ToListAsync();

                // Xử lý dữ liệu trong bộ nhớ
                var appConfig = await _appConfigRepository.GetQueryable().FirstOrDefaultAsync();
                var volumePredicate = BuildVolumePredicate(appConfig, filter.LevelSearchVolumne);
                var result = allData
                    // Bước 1: Nhóm theo keyword, domain, picName để tính max volume và đếm số ngày
                    .GroupBy(k => new { k.Keyword, k.Domain, k.PicName })
                    .Select(g => new
                    {
                        g.Key.Keyword,
                        g.Key.Domain,
                        g.Key.PicName,
                        NumDomainDays = g.Select(x => x.RankingDate).Distinct().Count(),
                        Top1 = g.Sum(x => x.Rank == 1 ? 1 : 0),
                        Top2 = g.Sum(x => x.Rank == 2 ? 1 : 0),
                        Top3 = g.Sum(x => x.Rank == 3 ? 1 : 0),
                        Top4 = g.Sum(x => x.Rank == 4 ? 1 : 0),
                        Top5 = g.Sum(x => x.Rank == 5 ? 1 : 0),
                        Top6 = g.Sum(x => x.Rank == 6 ? 1 : 0),
                        Top7 = g.Sum(x => x.Rank == 7 ? 1 : 0),
                        Top8 = g.Sum(x => x.Rank == 8 ? 1 : 0),
                        Top9 = g.Sum(x => x.Rank == 9 ? 1 : 0),
                        Top10 = g.Sum(x => x.Rank == 10 ? 1 : 0),
                        MaxVolume = g.Max(k => k.Volume2),
                        TotalOnTops = g.Count()
                    })
                    // Bước 2: Lọc theo LevelSearchVolume (theo AppConfig)
                    .Where(x => volumePredicate(x.MaxVolume))
                    // Bước 3: Nhóm lại theo keyword và picName để tổng hợp
                    .GroupBy(x => new { x.Keyword, x.PicName })
                    .Select(g => 
                    {
                        // Tạo dictionary để lưu trữ số ngày của từng domain
                        var domainDays = g.ToDictionary(x => x.Domain, x => x.NumDomainDays);
                        // tạo dictionary để lưu lưu trữ số lần rank 1- 10 của từng domain
                        // chỉ lưu lại các domain có top > 0
                        var domainTops = g.ToDictionary(
                            x => x.Domain, 
                            x => new[] 
                            {
                                ("Top1", x.Top1), ("Top2", x.Top2), ("Top3", x.Top3),
                                ("Top4", x.Top4), ("Top5", x.Top5), ("Top6", x.Top6),
                                ("Top7", x.Top7), ("Top8", x.Top8), ("Top9", x.Top9), ("Top10", x.Top10)
                            }
                            .Where(t => t.Item2 > 0)
                            .ToDictionary(t => t.Item1, t => t.Item2)
                        );
                        int totalOnTop = g.Sum(x => x.TotalOnTops);
                        return new ByKeywordsSummaryDto
                        {
                            Keyword = g.Key.Keyword,
                            PicName = g.Key.PicName,
                            Volume = g.Max(x => x.MaxVolume),
                            Domains = g.Select(x => x.Domain).Distinct().OrderBy(d => d).ToList(),
                            DomainDays = domainDays,
                            TotalOnTop =totalOnTop,
                            DomainTops = domainTops
                        };
                    })
                    .OrderByDescending(x => x.Volume)
                    .ToList();

                response.Data.RawData = result;
                response.Status = true;
                return response;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.Status = false;
                return response;
            }
        }


        public async Task<ResponseHttpBase<SeoStatRow>> GetReportRankingDetailBODAsync(KeywordRankingFilter filter)
        {
            var appConfig = await _appConfigRepository.GetQueryable().FirstOrDefaultAsync();
            var response = new ResponseHttpBase<SeoStatRow>
            {
                Data = new SeoStatRow()
            };
            
            try
            {
                var brands  = await _brandRepository.GetQueryable()
                    .OrderBy(x => x.Odx)
                    .ToListAsync();
                var brandsData = brands.ToDictionary(x => x.Name, x => x.Note);
                response.Data.Brands.Add("All", "Summary");
                foreach (var brand in brandsData)
                {
                    response.Data.Brands.Add(brand.Key, brand.Value);
                }

                var query = from k in _keywordRankingRepository.GetQueryable()
                    where k.RankingDate.Year == filter.FromDate.Value.Year
                          && (k.RankingDate >= filter.FromDate && k.RankingDate <= filter.ToDate)
                          && (string.IsNullOrEmpty(filter.PicName) ? true :
                          k.PicName.Trim().ToLower() == filter.PicName.Trim().ToLower())
                    group k by new
                    {
                        TopRange = k.Rank <= 5 ? TopRange.Top1ToTop5 : TopRange.Top6ToTop10,
                        VolumeRange = k.Volume2 <= 100000 ? LevelSearchVolumne.Easy :
                            k.Volume2 > 100000 && k.Volume2 <= 500000 ? LevelSearchVolumne.Medium :
                            k.Volume2 > 500000 ? LevelSearchVolumne.Hard :
                            LevelSearchVolumne.Hard,
                        Month = k.RankingDate.Month,
                        Brand = k.Brand
                    }
                    into g
                    select new SeoStatCell
                    {
                        Brand = g.Key.Brand,
                        TopRange = g.Key.TopRange,
                        VolumeRange = g.Key.VolumeRange,
                        Month = g.Key.Month,
                        ListKeyWord = g.Select(x => x.Keyword).Distinct().ToList(),
                        ListDomain = g.Select(x => x.Domain).Distinct().ToList(),
                        KeyWords = g.Select(x => x.Keyword).Distinct().Count(),
                        Domains = g.Select(x => x.Domain).Distinct().Count(),
                        Count = g.Count()
                    };
                
                var result = query.ToList();
                var monthData = new Dictionary<int, List<SeoStatCell>>();
                var monthAllData = new Dictionary<int, List<SeoStatCell>>();
                response.Data.ReportByBrand["All"] = monthAllData;
                response.Data.TotalByBrandTotal["All"] = new Dictionary<int, TotalCell>();
                // Initialize data structures once
                for (int i = 1; i <= DateTime.UtcNow.Month; i++)
                {
                    monthData[i] = new List<SeoStatCell>();
                    monthAllData[i] = new List<SeoStatCell>();

                    // Pre-calculate all combinations
                    foreach (var topRange in new[] { TopRange.Top1ToTop5, TopRange.Top6ToTop10 })
                    {
                        foreach (var volumeRange in new[] { 
                            LevelSearchVolumne.VeryEasy,
                            LevelSearchVolumne.Easy, 
                            LevelSearchVolumne.Medium,
                            LevelSearchVolumne.Hard, 
                            LevelSearchVolumne.VeryHard, 
                            LevelSearchVolumne.ExtremeHard,
                            LevelSearchVolumne.HardLevel4 })
                        {
                            monthData[i].Add(new SeoStatCell
                            {
                                TopRange = topRange,
                                VolumeRange = volumeRange,
                                Month = i,
                                KeyWords = 0,
                                Domains = 0,
                                Count = 0,
                                ListKeyWord = new List<string>(),
                                ListDomain = new List<string>()
                            });

                            monthAllData[i].Add(new SeoStatCell
                            {
                                TopRange = topRange,
                                VolumeRange = volumeRange,
                                Month = i,
                                KeyWords = 0,
                                Domains = 0,
                                Count = 0,
                                ListKeyWord = new List<string>(),
                                ListDomain = new List<string>()
                            });
                        }
                    }
                }

                // Process data for each brand and accumulate "All" data
                foreach (var brand in brands)
                {
                    var brandData = new Dictionary<int, List<SeoStatCell>>();
                    for (int i = 1; i <= DateTime.UtcNow.Month; i++)
                    {
                        brandData[i] = monthData[i].Select(x => new SeoStatCell
                        {
                            TopRange = x.TopRange,
                            VolumeRange = x.VolumeRange,
                            Month = x.Month,
                            KeyWords = 0,
                            Domains = 0,
                            Count = 0,
                            ListKeyWord = new List<string>(),
                            ListDomain = new List<string>()
                        }).ToList();
                    }

                    foreach (var item in result.Where(x => x.Brand == brand.Name))
                    {
                        var existingCell = brandData[item.Month].FirstOrDefault(x => 
                            x.TopRange == item.TopRange && 
                            x.VolumeRange == item.VolumeRange);

                        var existingCellAll = monthAllData[item.Month].FirstOrDefault(x => 
                            x.TopRange == item.TopRange && 
                            x.VolumeRange == item.VolumeRange);

                        if (existingCell != null)
                        {
                            existingCell.KeyWords = item.KeyWords;
                            existingCell.Domains = item.Domains;
                            existingCell.Count = item.Count;
                            existingCell.ListKeyWord = item.ListKeyWord;
                            existingCell.ListDomain = item.ListDomain;
                        }

                        if (existingCellAll != null)
                        {
                            existingCellAll.KeyWords += item.KeyWords;
                            existingCellAll.Domains += item.Domains;
                            existingCellAll.Count += item.Count;
                        }
                    }

                    response.Data.TotalByBrandTotal[brand.Name] = new Dictionary<int, TotalCell>();
                    foreach (var month in brandData.Keys)
                    {
                        int totalKeyword = brandData[month].SelectMany(x => x.ListKeyWord).Distinct().Count();
                        int totalDomain = brandData[month].SelectMany(x => x.ListDomain).Distinct().Count();
                        int countAll = brandData[month].Sum(x => x.Count);
                        response.Data.TotalByBrandTotal[brand.Name][month]  = new TotalCell
                        {
                            TotalKeyWord = totalKeyword,
                            TotalDomain = totalDomain,
                            CountAll = countAll
                        };
                    }

                    response.Data.ReportByBrand[brand.Name] = brandData;
                }
                
                response.Data.TotalByBrandTotal["All"] = new Dictionary<int, TotalCell>();
                foreach (var month in monthAllData.Keys)
                {
                    var allData =response.Data.TotalByBrandTotal.Where(x => x.Key != "All").SelectMany(x => x.Value).ToList();
                    response.Data.TotalByBrandTotal["All"][month] = new TotalCell
                    {
                        TotalKeyWord = allData.Where(x => x.Key == month).Sum(x => x.Value.TotalKeyWord),
                        TotalDomain = allData.Where(x => x.Key == month).Sum(x => x.Value.TotalDomain),
                        CountAll = allData.Where(x => x.Key == month).Sum(x => x.Value.CountAll)
                    };
                }

                response.Data.ReportByBrand["All"] = monthAllData;
                response.Status = true;
                return response;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.Status = false;
                return response;
            }
        }

        public async Task<ResponseHttpBase<SeoStatRow>> GetReportRankingDetailAsync(KeywordRankingFilter filter)
        {
            var response = new ResponseHttpBase<SeoStatRow>
            {
                Data = new SeoStatRow()
            };
            
            try
            {
                var brands  = await _brandRepository.GetQueryable()
                    .OrderBy(x => x.Odx)
                    .ToListAsync();
                var brandsData = brands.ToDictionary(x => x.Name, x => x.Note);
                response.Data.Brands.Add("All", "Summary");
                foreach (var brand in brandsData)
                {
                    response.Data.Brands.Add(brand.Key, brand.Value);
                }

                var query = from k in _keywordRankingRepository.GetQueryable()
                    where k.RankingDate.Year == filter.FromDate.Value.Year
                          && (k.RankingDate >= filter.FromDate && k.RankingDate <= filter.ToDate)
                          && (string.IsNullOrEmpty(filter.PicName) ? true :
                          k.PicName.Trim().ToLower() == filter.PicName.Trim().ToLower())
                    group k by new
                    {
                        TopRange = k.Rank <= 5 ? TopRange.Top1ToTop5 : TopRange.Top6ToTop10,
                        VolumeRange = k.Volume2 <= 100000 ? LevelSearchVolumne.Easy :
                            k.Volume2 > 100000 && k.Volume2 <= 500000 ? LevelSearchVolumne.Medium :
                            k.Volume2 > 500000 && k.Volume2 <= 1000000 ? LevelSearchVolumne.Hard :
                            k.Volume2 > 1000000 && k.Volume2 <= 1500000 ? LevelSearchVolumne.VeryHard :
                            k.Volume2 > 1500000 ? LevelSearchVolumne.ExtremeHard :
                            LevelSearchVolumne.Hard,
                        Month = k.RankingDate.Month,
                        Brand = k.Brand
                    }
                    into g
                    select new SeoStatCell
                    {
                        Brand = g.Key.Brand,
                        TopRange = g.Key.TopRange,
                        VolumeRange = g.Key.VolumeRange,
                        Month = g.Key.Month,
                        ListKeyWord = g.Select(x => x.Keyword).Distinct().ToList(),
                        ListDomain = g.Select(x => x.Domain).Distinct().ToList(),
                        KeyWords = g.Select(x => x.Keyword).Distinct().Count(),
                        Domains = g.Select(x => x.Domain).Distinct().Count(),
                        Count = g.Count()
                    };
                
                var result = query.ToList();
                var monthData = new Dictionary<int, List<SeoStatCell>>();
                var monthAllData = new Dictionary<int, List<SeoStatCell>>();
                response.Data.ReportByBrand["All"] = monthAllData;
                response.Data.TotalByBrandTotal["All"] = new Dictionary<int, TotalCell>();
                // Initialize data structures once
                for (int i = 1; i <= DateTime.UtcNow.Month; i++)
                {
                    monthData[i] = new List<SeoStatCell>();
                    monthAllData[i] = new List<SeoStatCell>();

                    // Pre-calculate all combinations
                    foreach (var topRange in new[] { TopRange.Top1ToTop5, TopRange.Top6ToTop10 })
                    {
                        foreach (var volumeRange in new[] { LevelSearchVolumne.Easy, LevelSearchVolumne.Medium, LevelSearchVolumne.Hard, LevelSearchVolumne.VeryHard, LevelSearchVolumne.ExtremeHard })
                        {
                            monthData[i].Add(new SeoStatCell
                            {
                                TopRange = topRange,
                                VolumeRange = volumeRange,
                                Month = i,
                                KeyWords = 0,
                                Domains = 0,
                                Count = 0,
                                ListKeyWord = new List<string>(),
                                ListDomain = new List<string>()
                            });

                            monthAllData[i].Add(new SeoStatCell
                            {
                                TopRange = topRange,
                                VolumeRange = volumeRange,
                                Month = i,
                                KeyWords = 0,
                                Domains = 0,
                                Count = 0,
                                ListKeyWord = new List<string>(),
                                ListDomain = new List<string>()
                            });
                        }
                    }
                }

                // Process data for each brand and accumulate "All" data
                foreach (var brand in brands)
                {
                    var brandData = new Dictionary<int, List<SeoStatCell>>();
                    for (int i = 1; i <= DateTime.UtcNow.Month; i++)
                    {
                        brandData[i] = monthData[i].Select(x => new SeoStatCell
                        {
                            TopRange = x.TopRange,
                            VolumeRange = x.VolumeRange,
                            Month = x.Month,
                            KeyWords = 0,
                            Domains = 0,
                            Count = 0,
                            ListKeyWord = new List<string>(),
                            ListDomain = new List<string>()
                        }).ToList();
                    }

                    foreach (var item in result.Where(x => x.Brand == brand.Name))
                    {
                        var existingCell = brandData[item.Month].FirstOrDefault(x => 
                            x.TopRange == item.TopRange && 
                            x.VolumeRange == item.VolumeRange);

                        var existingCellAll = monthAllData[item.Month].FirstOrDefault(x => 
                            x.TopRange == item.TopRange && 
                            x.VolumeRange == item.VolumeRange);

                        if (existingCell != null)
                        {
                            existingCell.KeyWords = item.KeyWords;
                            existingCell.Domains = item.Domains;
                            existingCell.Count = item.Count;
                            existingCell.ListKeyWord = item.ListKeyWord;
                            existingCell.ListDomain = item.ListDomain;
                        }

                        if (existingCellAll != null)
                        {
                            existingCellAll.KeyWords += item.KeyWords;
                            existingCellAll.Domains += item.Domains;
                            existingCellAll.Count += item.Count;
                        }
                    }

                    response.Data.TotalByBrandTotal[brand.Name] = new Dictionary<int, TotalCell>();
                    foreach (var month in brandData.Keys)
                    {
                        int totalKeyword = brandData[month].SelectMany(x => x.ListKeyWord).Distinct().Count();
                        int totalDomain = brandData[month].SelectMany(x => x.ListDomain).Distinct().Count();
                        int countAll = brandData[month].Sum(x => x.Count);
                        response.Data.TotalByBrandTotal[brand.Name][month]  = new TotalCell
                        {
                            TotalKeyWord = totalKeyword,
                            TotalDomain = totalDomain,
                            CountAll = countAll
                        };
                    }

                    response.Data.ReportByBrand[brand.Name] = brandData;
                }
                
                response.Data.TotalByBrandTotal["All"] = new Dictionary<int, TotalCell>();
                foreach (var month in monthAllData.Keys)
                {
                    var allData =response.Data.TotalByBrandTotal.Where(x => x.Key != "All").SelectMany(x => x.Value).ToList();
                    response.Data.TotalByBrandTotal["All"][month] = new TotalCell
                    {
                        TotalKeyWord = allData.Where(x => x.Key == month).Sum(x => x.Value.TotalKeyWord),
                        TotalDomain = allData.Where(x => x.Key == month).Sum(x => x.Value.TotalDomain),
                        CountAll = allData.Where(x => x.Key == month).Sum(x => x.Value.CountAll)
                    };
                }

                response.Data.ReportByBrand["All"] = monthAllData;
                response.Status = true;
                return response;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.Status = false;
                return response;
            }
        }

        public async Task<ResponseHttpBaseBool> ImportExcelNewAsync(KeywordRankingImportRequest req)
        {
            try
            {
                using var stream = new MemoryStream(req.ExcelBytes);
                ExcelPackage.License.SetNonCommercialPersonal("NKai"); //This will also set the Company property to the organization name provided in the argument.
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

                var groupKeywords = await _groupKeywordRepository.GetQueryable()
                    .Select(x => new {x.GroupName, x.Keyword})
                    .Distinct()
                    .ToListAsync();

                var rankings = new List<KeywordRanking>();
                
                //main logic import file 
                int row = 2; // Start from row 4
                var endRow = worksheet.Dimension.End.Row;

                while (row <= endRow)
                {
                    DateTime dateValue;

                    var group = worksheet.Cells[row, 1].Value?.ToString() ?? string.Empty;
                    var brand = worksheet.Cells[row, 2].Value?.ToString() ?? string.Empty;
                    var keyword = worksheet.Cells[row, 3].Value?.ToString() ?? string.Empty;
                    var date = worksheet.Cells[row, 4].Value?.ToString() ?? string.Empty;
                    var rank = worksheet.Cells[row, 5].Value?.ToString() ?? string.Empty;
                    var domain = worksheet.Cells[row, 6].Value?.ToString() ?? string.Empty;
                    var volume1 = worksheet.Cells[row, 7].Value?.ToString() ?? string.Empty;
                    var volume2 = worksheet.Cells[row, 8].Value?.ToString() ?? string.Empty;
                    var picName = worksheet.Cells[row, 9].Value?.ToString() ?? string.Empty;

                    if (!DateTime.TryParseExact(date, "dd/MM/yyyy",
                           CultureInfo.InvariantCulture,
                           DateTimeStyles.None,
                           out dateValue))
                    {
                        throw new Exception("Format ngày không hợp lệ tại dòng " + row);
                    }

                    if (string.IsNullOrEmpty(rank) || 
                        string.IsNullOrEmpty(volume1) || 
                        string.IsNullOrEmpty(volume2) || 
                        string.IsNullOrEmpty(domain) || 
                        string.IsNullOrEmpty(picName) ||
                        string.IsNullOrEmpty(brand) ||
                        string.IsNullOrEmpty(keyword))
                    {
                        throw new Exception("Dữ liệu không hợp lệ tại dòng " + row);
                    }

                    var groupKeyword = string.IsNullOrEmpty(group) ?
                        (groupKeywords.FirstOrDefault(x => x.Keyword == keyword) != null ? groupKeywords.FirstOrDefault(x => x.Keyword == keyword).GroupName : string.Empty)
                     : group;

                    if(string.IsNullOrEmpty(groupKeyword))
                    {
                        throw new Exception("Group không tồn tại tại dòng " + row);
                    }

                    rankings.Add(new KeywordRanking
                    {
                        Group = groupKeyword,
                        Brand = brand,
                        Keyword = keyword,
                        RankingDate =dateValue,
                        Rank = int.Parse(rank),
                        Domain = domain,
                        Volume1 = int.Parse(volume1),
                        Volume2 = int.Parse(volume2),
                        PicName = picName,
                        CreatedAt = DateTime.UtcNow
                    });
                    row++;
                }

                // Save to database
                await _keywordRankingRepository.AddRangeAsync(rankings);
                return new ResponseHttpBaseBool{
                    Status = true,
                    Message = $"Import thành công {rankings.Count} dòng"
                };
            }
            catch (Exception ex)
            {
                // Log the exception if needed
                return new ResponseHttpBaseBool{
                    Status = false,
                    Message = ex.Message
                };
            }
        }

        public async Task<ResponseHttpBaseBool> DeleteDataOfCurrentMonthAsync()
        {
            try
            {
                var currentMonth = DateTime.UtcNow.Month;
                var currentYear = DateTime.UtcNow.Year; 
                var query = from k in _keywordRankingRepository.GetQueryable()
                    where k.RankingDate.Month == currentMonth && k.RankingDate.Year == currentYear
                    select k;
                await query.ToListAsync();
                
                return new ResponseHttpBaseBool{
                    Status = true,
                    Message = "Đã xoá dữ liệu tháng hiện tại"
                };
            }
            catch (Exception ex)
            {
                return new ResponseHttpBaseBool{
                    Status = false,
                    Message = ex.Message
                };
            }
        }


        public async Task<ResponseHttpBase<KeywordSeoPerformanceReportDto>> SEOPerformanceReportAsync(KeywordRankingFilter filter)
        {
            var response = new ResponseHttpBase<KeywordSeoPerformanceReportDto>
            {
                Data = new KeywordSeoPerformanceReportDto()
            };

            try
            {

                var appConfig = await _appConfigRepository.GetQueryable().FirstOrDefaultAsync();
                // Get all data within the date range
                var allData = await _keywordRankingRepository.GetQueryable()
                    .Where(k => k.RankingDate >= filter.FromDate && k.RankingDate <= filter.ToDate
                          && (string.IsNullOrEmpty(filter.Group) || (!string.IsNullOrEmpty(k.Group) && k.Group.ToLower().Contains(filter.Group.ToLower())))
                          && (filter.GroupNames.Any() ? (k.Group != null && filter.GroupNames.Contains(k.Group)) : true)
                        && (filter.Brands.Any() ? (k.Brand != null && filter.Brands.Contains(k.Brand)) : true)
                          && (string.IsNullOrEmpty(filter.PicName) || (!string.IsNullOrEmpty(k.PicName) && k.PicName.ToLower().Contains(filter.PicName.ToLower())))
                          && (filter.PicNames.Any() ? (k.PicName != null && filter.PicNames.Contains(k.PicName.ToLower())) : true))
                    .Select(k => new
                    {
                        Result = filter.ReportType == ReportType.Keyword ? k.Keyword : k.Domain,
                        k.PicName,
                        k.Volume2,
                        k.Rank
                    })
                    .ToListAsync();

                // Group by keyword and pic_name to get max volume
                var keywordDifficulty = allData
                    .GroupBy(k => new {
                        k.Result,
                        k.PicName
                    })
                    .Select(g => new
                    {
                        g.Key.Result,
                        g.Key.PicName,
                        MaxVolume = g.Max(x => x.Volume2),
                        Difficulty = GetLevelSearchVolumne(appConfig, g.Max(x => x.Volume2))
                    })
                    .ToList();

                // Label keywords by difficulty
                var labeledKeywords =  keywordDifficulty
                    .Select(kd => new
                    {
                        kd.Result,
                        kd.PicName,
                        Difficulty = GetLevelSearchVolumne(appConfig, kd.MaxVolume)
                    })
                    .Where(x => x.Difficulty != null)
                    .ToList();

                // Join with original data to get rankings
                var joinedRanking = allData
                    .Join(labeledKeywords,
                        kr => new { kr.Result, kr.PicName },
                        lk => new { lk.Result, lk.PicName },
                        (kr, lk) => new
                        {
                            kr.PicName,
                            kr.Result,
                            kr.Rank,
                            lk.Difficulty
                        })
                    .ToList();

                // Calculate final metrics grouped by pic_name
                var performanceData = joinedRanking
                    .GroupBy(x => x.PicName)
                    .Select(g => new SeoPerformanceDetailDto
                    {
                        PicName = g.Key,
                        VeryEasyTitle = "Rất Dễ (" + GetTitle(appConfig.SearchVolumeVeryEasyRange) + ")",
                        EasyTitle = "Dễ (" + GetTitle(appConfig.SearchVolumeEasyRange) + ")",
                        MediumTitle = "Trung bình khó (" + GetTitle(appConfig.SearchVolumeMediumRange) + ")",
                        HardTitle = "Khó (" + GetTitle(appConfig.SearchVolumeHardLevel1Range) + ")",
                        VeryHardTitle = "Khó cao (" + GetTitle(appConfig.SearchVolumeHardLevel2Range) + ")",
                        ExtremeHardTitle = "Rất Khó (" + GetTitle(appConfig.SearchVolumeHardLevel3Range) + ")",
                        HardLevel4Title = "Cực Khó (" + GetTitle(appConfig.SearchVolumeHardLevel4Range) + ")",
                        HardLevel5Title = "Siêu Khó (" + GetTitle(appConfig.SearchVolumeHardLevel5Range) + ")",
                        VeryEasy = g.Where(x => x.Difficulty == LevelSearchVolumne.VeryEasy).Select(x => x.Result).Distinct().Count(),
                        VeryEasyTop1 = g.Count(x => x.Difficulty == LevelSearchVolumne.VeryEasy && x.Rank == 1),
                        VeryEasyTop2 = g.Count(x => x.Difficulty == LevelSearchVolumne.VeryEasy && x.Rank == 2),
                        VeryEasyTop3 = g.Count(x => x.Difficulty == LevelSearchVolumne.VeryEasy && x.Rank == 3),
                        VeryEasyTop4 = g.Count(x => x.Difficulty == LevelSearchVolumne.VeryEasy && x.Rank == 4),
                        VeryEasyTop5 = g.Count(x => x.Difficulty == LevelSearchVolumne.VeryEasy && x.Rank == 5),
                        VeryEasyTop6 = g.Count(x => x.Difficulty == LevelSearchVolumne.VeryEasy && x.Rank == 6),
                        VeryEasyTop7 = g.Count(x => x.Difficulty == LevelSearchVolumne.VeryEasy && x.Rank == 7),
                        VeryEasyTop8 = g.Count(x => x.Difficulty == LevelSearchVolumne.VeryEasy && x.Rank == 8),
                        VeryEasyTop9 = g.Count(x => x.Difficulty == LevelSearchVolumne.VeryEasy && x.Rank == 9),
                        VeryEasyTop10 = g.Count(x => x.Difficulty == LevelSearchVolumne.VeryEasy && x.Rank == 10),

                        Easy = g.Where(x => x.Difficulty == LevelSearchVolumne.Easy).Select(x => x.Result).Distinct().Count(),
                        EasyTop1 = g.Count(x => x.Difficulty == LevelSearchVolumne.Easy && x.Rank == 1),
                        EasyTop2 = g.Count(x => x.Difficulty == LevelSearchVolumne.Easy && x.Rank == 2),
                        EasyTop3 = g.Count(x => x.Difficulty == LevelSearchVolumne.Easy && x.Rank == 3),
                        EasyTop4 = g.Count(x => x.Difficulty == LevelSearchVolumne.Easy && x.Rank == 4),
                        EasyTop5 = g.Count(x => x.Difficulty == LevelSearchVolumne.Easy && x.Rank == 5),
                        EasyTop6 = g.Count(x => x.Difficulty == LevelSearchVolumne.Easy && x.Rank == 6),
                        EasyTop7 = g.Count(x => x.Difficulty == LevelSearchVolumne.Easy && x.Rank == 7),
                        EasyTop8 = g.Count(x => x.Difficulty == LevelSearchVolumne.Easy && x.Rank == 8),
                        EasyTop9 = g.Count(x => x.Difficulty == LevelSearchVolumne.Easy && x.Rank == 9),
                        EasyTop10 = g.Count(x => x.Difficulty == LevelSearchVolumne.Easy && x.Rank == 10),
                        Medium = g.Where(x => x.Difficulty == LevelSearchVolumne.Medium).Select(x => x.Result).Distinct().Count(),
                        MediumTop1 = g.Count(x => x.Difficulty == LevelSearchVolumne.Medium && x.Rank == 1),
                        MediumTop2 = g.Count(x => x.Difficulty == LevelSearchVolumne.Medium && x.Rank == 2),
                        MediumTop3 = g.Count(x => x.Difficulty == LevelSearchVolumne.Medium && x.Rank == 3),
                        MediumTop4 = g.Count(x => x.Difficulty == LevelSearchVolumne.Medium && x.Rank == 4),
                        MediumTop5 = g.Count(x => x.Difficulty == LevelSearchVolumne.Medium && x.Rank == 5),
                        MediumTop6 = g.Count(x => x.Difficulty == LevelSearchVolumne.Medium && x.Rank == 6),
                        MediumTop7 = g.Count(x => x.Difficulty == LevelSearchVolumne.Medium && x.Rank == 7),
                        MediumTop8 = g.Count(x => x.Difficulty == LevelSearchVolumne.Medium && x.Rank == 8),
                        MediumTop9 = g.Count(x => x.Difficulty == LevelSearchVolumne.Medium && x.Rank == 9),
                        MediumTop10 = g.Count(x => x.Difficulty == LevelSearchVolumne.Medium && x.Rank == 10),
                        Hard = g.Where(x => x.Difficulty == LevelSearchVolumne.Hard).Select(x => x.Result).Count(), //Distinct().Count(),
                        HardTop1 = g.Count(x => x.Difficulty == LevelSearchVolumne.Hard && x.Rank == 1),
                        HardTop2 = g.Count(x => x.Difficulty == LevelSearchVolumne.Hard && x.Rank == 2),
                        HardTop3 = g.Count(x => x.Difficulty == LevelSearchVolumne.Hard && x.Rank == 3),
                        HardTop4 = g.Count(x => x.Difficulty == LevelSearchVolumne.Hard && x.Rank == 4),
                        HardTop5 = g.Count(x => x.Difficulty == LevelSearchVolumne.Hard && x.Rank == 5),
                        HardTop6 = g.Count(x => x.Difficulty == LevelSearchVolumne.Hard && x.Rank == 6),
                        HardTop7 = g.Count(x => x.Difficulty == LevelSearchVolumne.Hard && x.Rank == 7),
                        HardTop8 = g.Count(x => x.Difficulty == LevelSearchVolumne.Hard && x.Rank == 8),
                        HardTop9 = g.Count(x => x.Difficulty == LevelSearchVolumne.Hard && x.Rank == 9),
                        HardTop10 = g.Count(x => x.Difficulty == LevelSearchVolumne.Hard && x.Rank == 10),
                        VeryHard = g.Where(x => x.Difficulty == LevelSearchVolumne.VeryHard).Select(x => x.Result).Distinct().Count(),
                        VeryHardTop1 = g.Count(x => x.Difficulty == LevelSearchVolumne.VeryHard && x.Rank == 1),
                        VeryHardTop2 = g.Count(x => x.Difficulty == LevelSearchVolumne.VeryHard && x.Rank == 2),
                        VeryHardTop3 = g.Count(x => x.Difficulty == LevelSearchVolumne.VeryHard && x.Rank == 3),
                        VeryHardTop4 = g.Count(x => x.Difficulty == LevelSearchVolumne.VeryHard && x.Rank == 4),
                        VeryHardTop5 = g.Count(x => x.Difficulty == LevelSearchVolumne.VeryHard && x.Rank == 5),
                        VeryHardTop6 = g.Count(x => x.Difficulty == LevelSearchVolumne.VeryHard && x.Rank == 6),
                        VeryHardTop7 = g.Count(x => x.Difficulty == LevelSearchVolumne.VeryHard && x.Rank == 7),
                        VeryHardTop8 = g.Count(x => x.Difficulty == LevelSearchVolumne.VeryHard && x.Rank == 8),
                        VeryHardTop9 = g.Count(x => x.Difficulty == LevelSearchVolumne.VeryHard && x.Rank == 9),
                        VeryHardTop10 = g.Count(x => x.Difficulty == LevelSearchVolumne.VeryHard && x.Rank == 10),
                        ExtremeHard = g.Where(x => x.Difficulty == LevelSearchVolumne.ExtremeHard).Select(x => x.Result).Distinct().Count(),
                        ExtremeHardTop1 = g.Count(x => x.Difficulty == LevelSearchVolumne.ExtremeHard && x.Rank == 1),
                        ExtremeHardTop2 = g.Count(x => x.Difficulty == LevelSearchVolumne.ExtremeHard && x.Rank == 2),
                        ExtremeHardTop3 = g.Count(x => x.Difficulty == LevelSearchVolumne.ExtremeHard && x.Rank == 3),
                        ExtremeHardTop4 = g.Count(x => x.Difficulty == LevelSearchVolumne.ExtremeHard && x.Rank == 4),
                        ExtremeHardTop5 = g.Count(x => x.Difficulty == LevelSearchVolumne.ExtremeHard && x.Rank == 5),
                        ExtremeHardTop6 = g.Count(x => x.Difficulty == LevelSearchVolumne.ExtremeHard && x.Rank == 6),
                        ExtremeHardTop7 = g.Count(x => x.Difficulty == LevelSearchVolumne.ExtremeHard && x.Rank == 7),
                        ExtremeHardTop8 = g.Count(x => x.Difficulty == LevelSearchVolumne.ExtremeHard && x.Rank == 8),
                        ExtremeHardTop9 = g.Count(x => x.Difficulty == LevelSearchVolumne.ExtremeHard && x.Rank == 9),
                        ExtremeHardTop10 = g.Count(x => x.Difficulty == LevelSearchVolumne.ExtremeHard && x.Rank == 10),
                        HardLevel4 = g.Where(x => x.Difficulty == LevelSearchVolumne.HardLevel4).Select(x => x.Result).Distinct().Count(),
                        HardLevel4Top1 = g.Count(x => x.Difficulty == LevelSearchVolumne.HardLevel4 && x.Rank == 1),
                        HardLevel4Top2 = g.Count(x => x.Difficulty == LevelSearchVolumne.HardLevel4 && x.Rank == 2),
                        HardLevel4Top3 = g.Count(x => x.Difficulty == LevelSearchVolumne.HardLevel4 && x.Rank == 3),
                        HardLevel4Top4 = g.Count(x => x.Difficulty == LevelSearchVolumne.HardLevel4 && x.Rank == 4),
                        HardLevel4Top5 = g.Count(x => x.Difficulty == LevelSearchVolumne.HardLevel4 && x.Rank == 5),
                        HardLevel4Top6 = g.Count(x => x.Difficulty == LevelSearchVolumne.HardLevel4 && x.Rank == 6),
                        HardLevel4Top7 = g.Count(x => x.Difficulty == LevelSearchVolumne.HardLevel4 && x.Rank == 7),
                        HardLevel4Top8 = g.Count(x => x.Difficulty == LevelSearchVolumne.HardLevel4 && x.Rank == 8),
                        HardLevel4Top9 = g.Count(x => x.Difficulty == LevelSearchVolumne.HardLevel4 && x.Rank == 9),
                        HardLevel4Top10 = g.Count(x => x.Difficulty == LevelSearchVolumne.HardLevel4 && x.Rank == 10),
                        HardLevel5 = g.Where(x => x.Difficulty == LevelSearchVolumne.HardLevel4).Select(x => x.Result).Distinct().Count(),
                        HardLevel5Top1 = g.Count(x => x.Difficulty == LevelSearchVolumne.HardLevel5 && x.Rank == 1),
                        HardLevel5Top2 = g.Count(x => x.Difficulty == LevelSearchVolumne.HardLevel5 && x.Rank == 2),
                        HardLevel5Top3 = g.Count(x => x.Difficulty == LevelSearchVolumne.HardLevel5 && x.Rank == 3),
                        HardLevel5Top4 = g.Count(x => x.Difficulty == LevelSearchVolumne.HardLevel5 && x.Rank == 4),
                        HardLevel5Top5 = g.Count(x => x.Difficulty == LevelSearchVolumne.HardLevel5 && x.Rank == 5),
                        HardLevel5Top6 = g.Count(x => x.Difficulty == LevelSearchVolumne.HardLevel5 && x.Rank == 6),
                        HardLevel5Top7 = g.Count(x => x.Difficulty == LevelSearchVolumne.HardLevel5 && x.Rank == 7),
                        HardLevel5Top8 = g.Count(x => x.Difficulty == LevelSearchVolumne.HardLevel5 && x.Rank == 8),
                        HardLevel5Top9 = g.Count(x => x.Difficulty == LevelSearchVolumne.HardLevel5 && x.Rank == 9),
                        HardLevel5Top10 = g.Count(x => x.Difficulty == LevelSearchVolumne.HardLevel5 && x.Rank == 10)
                    })
                    .OrderBy(x => x.PicName)
                    .ToList();

                response.Data.RawData = performanceData;

                
                //-- Gộp thành chuỗi kw (số lần)
                var rankedKeywords = joinedRanking
                .Select(x => new {
                    x.PicName,
                    x.Difficulty,
                    x.Result,
                    RankGroup = x.Rank
                })
                .ToList();

                // Đếm số lần theo keyword + rank group
                var keywordCounts = rankedKeywords
                    .GroupBy(x => new {
                        x.PicName,
                        x.Difficulty,
                        x.RankGroup,
                        x.Result
                    })
                    .Select(g => new {
                        g.Key.PicName,
                        g.Key.Difficulty,
                        g.Key.RankGroup,
                        g.Key.Result,
                        TimesOnTop = g.Count()
                    })
                    .ToList();

                // Transform data for concatenated keyword strings
                var keywordStringData = keywordCounts
                    .GroupBy(x => x.PicName)
                    .Select(g => new SeoPerformanceDetailByResultDto
                    {
                        PicName = g.Key,
                        VeryEasyTitle = "Rất Dễ (" + GetTitle(appConfig.SearchVolumeVeryEasyRange) + ")",
                        EasyTitle = "Dễ (" + GetTitle(appConfig.SearchVolumeEasyRange) + ")",
                        MediumTitle = "Trung bình khó (" + GetTitle(appConfig.SearchVolumeMediumRange) + ")",
                        HardTitle = "Khó (" + GetTitle(appConfig.SearchVolumeHardLevel1Range) + ")",
                        VeryHardTitle = "Khó cao (" + GetTitle(appConfig.SearchVolumeHardLevel2Range) + ")",
                        ExtremeHardTitle = "Rất Khó (" + GetTitle(appConfig.SearchVolumeHardLevel3Range) + ")",
                        HardLevel4Title = "Cực Khó (" + GetTitle(appConfig.SearchVolumeHardLevel4Range) + ")",
                        HardLevel5Title = "Siêu Khó (" + GetTitle(appConfig.SearchVolumeHardLevel5Range) + ")",
                        VeryEasyResults = UpdateDataToDictionary( g.Where(x => x.Difficulty == LevelSearchVolumne.VeryEasy)
                        .Select(x => new GroupResponseByResultAndRankDto { RankGroup = x.RankGroup, Result = x.Result, TimesOnTop = x.TimesOnTop }).ToList()
                        ),
                        EasyResults = UpdateDataToDictionary( g.Where(x => x.Difficulty == LevelSearchVolumne.Easy)
                        .Select(x => new GroupResponseByResultAndRankDto { RankGroup = x.RankGroup, Result = x.Result, TimesOnTop = x.TimesOnTop }).ToList()
                        ), 
                        MediumResults = UpdateDataToDictionary( g.Where(x => x.Difficulty == LevelSearchVolumne.Medium)
                        .Select(x => new GroupResponseByResultAndRankDto { RankGroup = x.RankGroup, Result = x.Result, TimesOnTop = x.TimesOnTop }).ToList()
                        ),
                        HardResults = UpdateDataToDictionary( g.Where(x => x.Difficulty == LevelSearchVolumne.Hard)
                        .Select(x => new GroupResponseByResultAndRankDto { RankGroup = x.RankGroup, Result = x.Result, TimesOnTop = x.TimesOnTop }).ToList()
                        ),
                        VeryHardResults = UpdateDataToDictionary( g.Where(x => x.Difficulty == LevelSearchVolumne.VeryHard)
                        .Select(x => new GroupResponseByResultAndRankDto { RankGroup = x.RankGroup, Result = x.Result, TimesOnTop = x.TimesOnTop }).ToList()
                        ),
                        ExtremeHardResults = UpdateDataToDictionary( g.Where(x => x.Difficulty == LevelSearchVolumne.ExtremeHard)
                        .Select(x => new GroupResponseByResultAndRankDto { RankGroup = x.RankGroup, Result = x.Result, TimesOnTop = x.TimesOnTop }).ToList()
                        ),
                        HardLevel4Results = UpdateDataToDictionary( g.Where(x => x.Difficulty == LevelSearchVolumne.HardLevel4)   
                        .Select(x => new GroupResponseByResultAndRankDto { RankGroup = x.RankGroup, Result = x.Result, TimesOnTop = x.TimesOnTop }).ToList()
                        ),
                        HardLevel5Results = UpdateDataToDictionary( g.Where(x => x.Difficulty == LevelSearchVolumne.HardLevel5)
                        .Select(x => new GroupResponseByResultAndRankDto { RankGroup = x.RankGroup, Result = x.Result, TimesOnTop = x.TimesOnTop }).ToList()
                        ),
                    })
                    .OrderBy(x => x.PicName)
                    .ToList();

                response.Data.RawDataByKeywordOrDomain = keywordStringData;

                response.Status = true;
                return response;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.Status = false;
                return response;
            }
        }

        private Func<decimal, bool> BuildVolumePredicate(AppConfig appConfig, LevelSearchVolumne selectedLevel)
        {
            // Fallback: nếu không chọn mức độ thì không lọc
            if (selectedLevel == LevelSearchVolumne.All)
            {
                return _ => true;
            }

            (int min, int max)? TryParseRange(string? range)
            {
                if (string.IsNullOrWhiteSpace(range)) return null;
                var parts = range.Split('-', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                if (parts.Length != 2) return null;
                if (int.TryParse(parts[0], out var from) && int.TryParse(parts[1], out var to))
                {
                    return (from, to);
                }
                return null;
            }

            bool InRange(decimal value, (int min, int max)? range)
            {
                return range.HasValue && value >= range.Value.min && value < range.Value.max;
            }

            var veryEasy = TryParseRange(appConfig?.SearchVolumeVeryEasyRange);
            var easy = TryParseRange(appConfig?.SearchVolumeEasyRange);
            var medium = TryParseRange(appConfig?.SearchVolumeMediumRange);
            var hard1 = TryParseRange(appConfig?.SearchVolumeHardLevel1Range);
            var hard2 = TryParseRange(appConfig?.SearchVolumeHardLevel2Range);
            var hard3 = TryParseRange(appConfig?.SearchVolumeHardLevel3Range);
            var hard4 = TryParseRange(appConfig?.SearchVolumeHardLevel4Range);

            return selectedLevel switch
            {
                LevelSearchVolumne.VeryEasy => v => InRange(v, veryEasy),
                LevelSearchVolumne.Easy => v => InRange(v, easy),
                LevelSearchVolumne.Medium => v => InRange(v, medium),
                LevelSearchVolumne.Hard => v => InRange(v, hard1),
                LevelSearchVolumne.VeryHard => v => InRange(v, hard2),
                LevelSearchVolumne.ExtremeHard => v => InRange(v, hard3),
                // Nếu có cấp độ HardLevel4 trong enum
                _ => v => InRange(v, hard4)
            };
        }


        private LevelSearchVolumne GetLevelSearchVolumne(AppConfig appConfig, decimal maxVolume)
        {
            var volumeVeryEasy = appConfig.SearchVolumeVeryEasyRange.Split('-').Select(x => int.Parse(x)).ToList();
            var volumeEasy = appConfig.SearchVolumeEasyRange.Split('-').Select(x => int.Parse(x)).ToList();
            var volumeMedium = appConfig.SearchVolumeMediumRange.Split('-').Select(x => int.Parse(x)).ToList();
            var hard1 = appConfig.SearchVolumeHardLevel1Range.Split('-').Select(x => int.Parse(x)).ToList();
            var hard2 = appConfig.SearchVolumeHardLevel2Range.Split('-').Select(x => int.Parse(x)).ToList();
            var hard3 = appConfig.SearchVolumeHardLevel3Range.Split('-').Select(x => int.Parse(x)).ToList();
            var hard4 = appConfig.SearchVolumeHardLevel4Range.Split('-').Select(x => int.Parse(x)).ToList();
            var hard5 = appConfig.SearchVolumeHardLevel5Range.Split('-').Select(x => int.Parse(x)).ToList();

            return maxVolume switch
            {
                var v when v >= volumeVeryEasy[0] && v <= volumeVeryEasy[1] => LevelSearchVolumne.VeryEasy,
                var v when v >= volumeEasy[0] && v <= volumeEasy[1] => LevelSearchVolumne.Easy,
                var v when v >= volumeMedium[0] && v <= volumeMedium[1] => LevelSearchVolumne.Medium,
                var v when v >= hard1[0] && v <= hard1[1] => LevelSearchVolumne.Hard,
                var v when v >= hard2[0] && v <= hard2[1] => LevelSearchVolumne.VeryHard,
                var v when v >= hard3[0] && v <= hard3[1] => LevelSearchVolumne.ExtremeHard,
                var v when v >= hard4[0] && v <= hard4[1] => LevelSearchVolumne.HardLevel4,
                var v when v >= hard5[0] && v <= hard5[1] => LevelSearchVolumne.HardLevel5,
                _ => LevelSearchVolumne.VeryEasy
            };
        }


        private LevelSearchVolumne GetLevelSearchVolumneBOD(AppConfig appConfig, decimal maxVolume)
        {
            return maxVolume switch
            {
                var v when v >= 0 && v <= 100000 => LevelSearchVolumne.Easy,
                var v when v >= 100001 && v <= 500000 => LevelSearchVolumne.Medium,
                var v when v >= 500001  => LevelSearchVolumne.Hard,
                _ => LevelSearchVolumne.Hard
            };
        }
        private TopRange GetTopRange(int rank)
        {
            switch (rank)
            {
                case  1:
                    return TopRange.Top1;
                case  2 or 3:
                    return TopRange.Top2ToTop3;
                case 4 or 5:
                    return TopRange.Top4ToTop5;
                case 6 or 7:
                    return TopRange.Top6ToTop7;
                case 8 or 9 or 10:
                    return TopRange.Top8ToTop10;
                default:
                    return TopRange.Top8ToTop10;
            }
        }

        private TopRange GetTopRangeBOD(int rank)
        {
            switch (rank)
            {
                case  <6 and > 0:
                    return TopRange.Top1ToTop5;
                case  >= 6:
                    return TopRange.Top6ToTop10;
                
                default:
                    return TopRange.Top1ToTop5;
            }
        }

        private string GetTitle(string fromToTitle)
        {
            var volumes = fromToTitle.Split('-').Select(x => x).ToList();
            return  StringExtensions.FormatThousand(volumes[0]) + " - " + StringExtensions.FormatThousand(volumes[1]);
        }



        private async Task<ResponseHttpBase<SeoStatRow>> GetReportRankingDetailForExcelAsync(KeywordRankingFilter filter)
        {
            var response = new ResponseHttpBase<SeoStatRow>
            {
                Data = new SeoStatRow()
            };
            
            try
            {
                var brands  = await _brandRepository.GetQueryable()
                    .OrderBy(x => x.Odx)
                    .ToListAsync();
                var brandsData = brands.ToDictionary(x => x.Name, x => x.Note);
                response.Data.Brands.Add("All", "SUMMARY");
                foreach (var brand in brandsData)
                {
                    response.Data.Brands.Add(brand.Key, brand.Value);
                }

                var query = from k in _keywordRankingRepository.GetQueryable()
                    where k.RankingDate.Year == filter.FromDate.Value.Year
                          && (string.IsNullOrEmpty(filter.PicName) ? true :
                          k.PicName.Trim().ToLower() == filter.PicName.Trim().ToLower())
                    group k by new
                    {
                        TopRange = k.Rank <= 5 ? TopRange.Top1ToTop5 : TopRange.Top6ToTop10,
                        VolumeRange = k.Volume2 <= 100000 ? LevelSearchVolumne.Easy :
                            k.Volume2 > 100000 && k.Volume2 <= 500000 ? LevelSearchVolumne.Medium :
                            LevelSearchVolumne.Hard,
                        Month = k.RankingDate.Month,
                        Brand = k.Brand
                    }
                    into g
                    select new SeoStatCell
                    {
                        Brand = g.Key.Brand,
                        TopRange = g.Key.TopRange,
                        VolumeRange = g.Key.VolumeRange,
                        Month = g.Key.Month,
                        ListKeyWord = g.Select(x => x.Keyword).Distinct().ToList(),
                        ListDomain = g.Select(x => x.Domain).Distinct().ToList(),
                        KeyWords = g.Select(x => x.Keyword).Distinct().Count(),
                        Domains = g.Select(x => x.Domain).Distinct().Count(),
                        Count = g.Count()
                    };
                
                var result = query.ToList();
                var monthData = new Dictionary<int, List<SeoStatCell>>();
                var monthAllData = new Dictionary<int, List<SeoStatCell>>();
                response.Data.ReportByBrand["All"] = monthAllData;
                response.Data.TotalByBrandTotal["All"] = new Dictionary<int, TotalCell>();
                // Initialize data structures once
                for (int i = 1; i <= DateTime.UtcNow.Month; i++)
                {
                    monthData[i] = new List<SeoStatCell>();
                    monthAllData[i] = new List<SeoStatCell>();

                    // Pre-calculate all combinations
                    foreach (var topRange in new[] { TopRange.Top1ToTop5, TopRange.Top6ToTop10 })
                    {
                        foreach (var volumeRange in new[] { LevelSearchVolumne.Easy, LevelSearchVolumne.Medium, LevelSearchVolumne.Hard, LevelSearchVolumne.VeryHard, LevelSearchVolumne.ExtremeHard, LevelSearchVolumne.HardLevel4 })
                        {
                            monthData[i].Add(new SeoStatCell
                            {
                                TopRange = topRange,
                                VolumeRange = volumeRange,
                                Month = i,
                                KeyWords = 0,
                                Domains = 0,
                                Count = 0,
                                ListKeyWord = new List<string>(),
                                ListDomain = new List<string>()
                            });

                            monthAllData[i].Add(new SeoStatCell
                            {
                                TopRange = topRange,
                                VolumeRange = volumeRange,
                                Month = i,
                                KeyWords = 0,
                                Domains = 0,
                                Count = 0,
                                ListKeyWord = new List<string>(),
                                ListDomain = new List<string>()
                            });
                        }
                    }
                }

                // Process data for each brand and accumulate "All" data
                foreach (var brand in brands)
                {
                    var brandData = new Dictionary<int, List<SeoStatCell>>();
                    for (int i = 1; i <= DateTime.UtcNow.Month; i++)
                    {
                        brandData[i] = monthData[i].Select(x => new SeoStatCell
                        {
                            TopRange = x.TopRange,
                            VolumeRange = x.VolumeRange,
                            Month = x.Month,
                            KeyWords = 0,
                            Domains = 0,
                            Count = 0,
                            ListKeyWord = new List<string>(),
                            ListDomain = new List<string>()
                        }).ToList();
                    }

                    foreach (var item in result.Where(x => x.Brand == brand.Name))
                    {
                        var existingCell = brandData[item.Month].FirstOrDefault(x => 
                            x.TopRange == item.TopRange && 
                            x.VolumeRange == item.VolumeRange);

                        var existingCellAll = monthAllData[item.Month].FirstOrDefault(x => 
                            x.TopRange == item.TopRange && 
                            x.VolumeRange == item.VolumeRange);

                        if (existingCell != null)
                        {
                            existingCell.KeyWords = item.KeyWords;
                            existingCell.Domains = item.Domains;
                            existingCell.Count = item.Count;
                            existingCell.ListKeyWord = item.ListKeyWord;
                            existingCell.ListDomain = item.ListDomain;
                        }

                        if (existingCellAll != null)
                        {
                            existingCellAll.KeyWords += item.KeyWords;
                            existingCellAll.Domains += item.Domains;
                            existingCellAll.Count += item.Count;
                        }
                    }

                    response.Data.TotalByBrandTotal[brand.Name] = new Dictionary<int, TotalCell>();
                    foreach (var month in brandData.Keys)
                    {
                        int totalKeyword = brandData[month].SelectMany(x => x.ListKeyWord).Distinct().Count();
                        int totalDomain = brandData[month].SelectMany(x => x.ListDomain).Distinct().Count();
                        int countAll = brandData[month].Sum(x => x.Count);
                        response.Data.TotalByBrandTotal[brand.Name][month]  = new TotalCell
                        {
                            TotalKeyWord = totalKeyword,
                            TotalDomain = totalDomain,
                            CountAll = countAll
                        };
                    }

                    response.Data.ReportByBrand[brand.Name] = brandData;
                }
                
                response.Data.TotalByBrandTotal["All"] = new Dictionary<int, TotalCell>();
                foreach (var month in monthAllData.Keys)
                {
                    var allData =response.Data.TotalByBrandTotal.Where(x => x.Key != "All").SelectMany(x => x.Value).ToList();
                    response.Data.TotalByBrandTotal["All"][month] = new TotalCell
                    {
                        TotalKeyWord = allData.Where(x => x.Key == month).Sum(x => x.Value.TotalKeyWord),
                        TotalDomain = allData.Where(x => x.Key == month).Sum(x => x.Value.TotalDomain),
                        CountAll = allData.Where(x => x.Key == month).Sum(x => x.Value.CountAll)
                    };
                }

                response.Data.ReportByBrand["All"] = monthAllData;
                response.Status = true;
                return response;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.Status = false;
                return response;
            }
        }

        public async Task<ResponseHttpBase<byte[]>> ExportExcelReportRankingDetailAsync(KeywordRankingFilter filter)
        {
            var response = new ResponseHttpBase<byte[]>();
            try
            {
                filter.ToDate = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1).AddDays(-1).AddHours(23).AddMinutes(59).AddSeconds(59); //ngày cuối tháng trước đó
                filter.FromDate = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month-2, 1).AddHours(0).AddMinutes(0).AddSeconds(0); //ngày đầu của (ToDate-1month) tháng trước đó

                var res = await GetReportRankingDetailForExcelAsync(filter);
                if(res.Status == false)
                {
                    response.Message = res.Message;
                    response.Status = false;
                    return response;
                }

                var data = res.Data;
                var brands = data.Brands.Keys.ToList();
                var brandNames = data.Brands.Values.ToList();


                ExcelPackage.License.SetNonCommercialPersonal("NKai"); //This will also set the Company property to the organization name provided in the argument.
                var excel = new ExcelPackage();
                var worksheet = excel.Workbook.Worksheets.Add($"Perf SEO {filter.ToDate.Value.ToString("MM/yyyy")}");

                // Define colors for alternating brands
                var brandColors = new string[] { "#FFB6C1", "#90EE90", "#FFE4B5" }; // Light pink, light green, light yellow

                int currentRow = 1;
                
                // Get the two months to compare
                var currentMonth = filter.ToDate.Value.Month;
                var previousMonth = currentMonth - 1;
                if (previousMonth <= 0)
                {
                    previousMonth = 12;
                }

                for (int brandIndex = 0; brandIndex < brands.Count; brandIndex++)
                {
                    var brand = brands[brandIndex];
                    var brandColor = brandColors[brandIndex % brandColors.Length];

                    // Brand header
                    worksheet.Cells[currentRow, 1, currentRow, 11].Merge = true;
                    var brandNote = data.Brands.ContainsKey(brand) ? data.Brands[brand] : brand;
                    worksheet.Cells[currentRow, 1].Value = $"{(brandIndex + 1).ToRoman()}. {brandNote}";
                    worksheet.Cells[currentRow, 1].Style.Font.Name = "Lora";
                    worksheet.Cells[currentRow, 1].Style.Font.Size = 13;
                    worksheet.Cells[currentRow, 1].Style.Font.Bold = true;
                    worksheet.Cells[currentRow, 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    worksheet.Cells[currentRow, 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    worksheet.Cells[currentRow, 1].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                    if(brandNote == "SUMMARY")
                    {
                        brandColor = "#CC0001";
                        worksheet.Cells[currentRow, 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.ColorTranslator.FromHtml(brandColor));
                        worksheet.Cells[currentRow, 1].Style.Font.Color.SetColor(System.Drawing.ColorTranslator.FromHtml("#FFFFFF"));
                    }else
                    {
                       worksheet.Cells[currentRow, 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.ColorTranslator.FromHtml(brandColor));
                    }
                    currentRow++;

                    // Sub headers
                    worksheet.Cells[currentRow, 1, currentRow + 1, 1].Merge = true;
                    worksheet.Cells[currentRow, 1].Value = "Top";
                    worksheet.Cells[currentRow, 1].Style.Font.Name = "Lora";
                    worksheet.Cells[currentRow, 1].Style.Font.Size = 10;
                    worksheet.Cells[currentRow, 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    worksheet.Cells[currentRow, 1].Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;

                    worksheet.Cells[currentRow, 2, currentRow + 1, 2].Merge = true;
                    worksheet.Cells[currentRow, 2].Value = "Độ khó keyword\n(Dựa vào Search Volume)";
                    worksheet.Cells[currentRow, 2].Style.Font.Name = "Lora";
                    worksheet.Cells[currentRow, 2].Style.Font.Size = 10;
                    worksheet.Cells[currentRow, 2].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    worksheet.Cells[currentRow, 2].Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
                    worksheet.Cells[currentRow, 2].Style.WrapText = true;

                                        // Current month header
                    worksheet.Cells[currentRow, 3, currentRow, 5].Merge = true;
                    worksheet.Cells[currentRow, 3].Value = $"Tháng {currentMonth}/{filter.ToDate.Value.Year}";
                    worksheet.Cells[currentRow, 3].Style.Font.Name = "Lora";
                    worksheet.Cells[currentRow, 3].Style.Font.Size = 10;
                    worksheet.Cells[currentRow, 3].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                    // Previous month header
                    worksheet.Cells[currentRow, 6, currentRow, 8].Merge = true;
                    worksheet.Cells[currentRow, 6].Value = $"Tháng {previousMonth}/{filter.ToDate.Value.Year}";
                    worksheet.Cells[currentRow, 6].Style.Font.Name = "Lora";
                    worksheet.Cells[currentRow, 6].Style.Font.Size = 10;
                    worksheet.Cells[currentRow, 6].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                    // Percentage change header
                    worksheet.Cells[currentRow, 9, currentRow, 11].Merge = true;
                    worksheet.Cells[currentRow, 9].Value = "% Tăng/Giảm";
                    worksheet.Cells[currentRow, 9].Style.Font.Name = "Lora";
                    worksheet.Cells[currentRow, 9].Style.Font.Size = 10;
                    worksheet.Cells[currentRow, 9].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                    currentRow++;

                    // Sub-sub headers
                    worksheet.Cells[currentRow, 3].Value = "Số keyword";
                    worksheet.Cells[currentRow, 4].Value = "Số domain";
                    worksheet.Cells[currentRow, 5].Value = "Số lần";
                    worksheet.Cells[currentRow, 6].Value = "Số keyword";
                    worksheet.Cells[currentRow, 7].Value = "Số domain";
                    worksheet.Cells[currentRow, 8].Value = "Số lần";
                    worksheet.Cells[currentRow, 9].Value = "Số keyword";
                    worksheet.Cells[currentRow, 10].Value = "Số domain";
                    worksheet.Cells[currentRow, 11].Value = "Số lần";

                    // Apply header styling
                    for (int col = 1; col <= 11; col++)
                    {
                        worksheet.Cells[currentRow - 1, col].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        worksheet.Cells[currentRow - 1, col].Style.Fill.BackgroundColor.SetColor(System.Drawing.ColorTranslator.FromHtml("#FFFFFF"));
                        worksheet.Cells[currentRow - 1, col].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                        worksheet.Cells[currentRow - 1, col].Style.Font.Name = "Lora";
                        worksheet.Cells[currentRow - 1, col].Style.Font.Size = 10;
                        worksheet.Cells[currentRow - 1, col].Style.Font.Bold = true;

                        worksheet.Cells[currentRow, col].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        worksheet.Cells[currentRow, col].Style.Fill.BackgroundColor.SetColor(System.Drawing.ColorTranslator.FromHtml("#FFFFFF"));
                        worksheet.Cells[currentRow, col].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                        worksheet.Cells[currentRow, col].Style.Font.Name = "Lora";
                        worksheet.Cells[currentRow, col].Style.Font.Size = 10;
                        worksheet.Cells[currentRow, col].Style.Font.Bold = true;
                        worksheet.Cells[currentRow, col].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    }

                    currentRow++;

                                    // Data rows for Top 5
                    var top5Row = currentRow;
                    worksheet.Cells[currentRow, 1, currentRow + 2, 1].Merge = true;
                    worksheet.Cells[currentRow, 1].Value = "5";
                    worksheet.Cells[currentRow, 1].Style.Font.Name = "Lora";
                    worksheet.Cells[currentRow, 1].Style.Font.Size = 10;
                    worksheet.Cells[currentRow, 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    worksheet.Cells[currentRow, 1].Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;

                    // Volume ranges for Top 5
                    var volumeRanges = new[] { "Dễ (<=100k)", "Trung bình (100k - 500k)", "Khó (>=500k)" };
                    var volumeEnums = new[] { LevelSearchVolumne.Easy, LevelSearchVolumne.Medium, LevelSearchVolumne.Hard };

                    for (int i = 0; i < 3; i++)
                    {
                        worksheet.Cells[currentRow, 2].Value = volumeRanges[i];
                        
                        // Get data for current month
                        var currentData = data.ReportByBrand.ContainsKey(brand) && data.ReportByBrand[brand].ContainsKey(currentMonth)
                            ? data.ReportByBrand[brand][currentMonth].FirstOrDefault(x => x.TopRange == TopRange.Top1ToTop5 && x.VolumeRange == volumeEnums[i])
                            : null;

                        // Get data for previous month
                        var previousData = data.ReportByBrand.ContainsKey(brand) && data.ReportByBrand[brand].ContainsKey(previousMonth)
                            ? data.ReportByBrand[brand][previousMonth].FirstOrDefault(x => x.TopRange == TopRange.Top1ToTop5 && x.VolumeRange == volumeEnums[i])
                            : null;

                        worksheet.Cells[currentRow, 3].Value = currentData?.KeyWords ?? 0;
                        worksheet.Cells[currentRow, 4].Value = currentData?.Domains ?? 0;
                        worksheet.Cells[currentRow, 5].Value = currentData?.Count ?? 0;
                        worksheet.Cells[currentRow, 6].Value = previousData?.KeyWords ?? 0;
                        worksheet.Cells[currentRow, 7].Value = previousData?.Domains ?? 0;
                        worksheet.Cells[currentRow, 8].Value = previousData?.Count ?? 0;

                        // Calculate percentage changes
                        var keywordChange = CalculatePercentageChange(previousData?.KeyWords ?? 0, currentData?.KeyWords ?? 0);
                        var domainChange = CalculatePercentageChange(previousData?.Domains ?? 0, currentData?.Domains ?? 0);
                        var countChange = CalculatePercentageChange(previousData?.Count ?? 0, currentData?.Count ?? 0);

                        worksheet.Cells[currentRow, 9].Value = keywordChange;
                        worksheet.Cells[currentRow, 10].Value = domainChange;
                        worksheet.Cells[currentRow, 11].Value = countChange;

                        // Apply styling for data rows
                        for (int col = 1; col <= 11; col++)
                        {
                            worksheet.Cells[currentRow, col].Style.Font.Name = "Lora";
                            worksheet.Cells[currentRow, col].Style.Font.Size = 10;
                            worksheet.Cells[currentRow, col].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                            worksheet.Cells[currentRow, col].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                        }

                        // Apply color formatting for percentage changes
                        ApplyPercentageChangeFormatting(worksheet, currentRow, 9, keywordChange);
                        ApplyPercentageChangeFormatting(worksheet, currentRow, 10, domainChange);
                        ApplyPercentageChangeFormatting(worksheet, currentRow, 11, countChange);

                        currentRow++;
                    }

                                        // Data rows for Top 10
                    var top10Row = currentRow;
                    worksheet.Cells[currentRow, 1, currentRow + 2, 1].Merge = true;
                    worksheet.Cells[currentRow, 1].Value = "10";
                    worksheet.Cells[currentRow, 1].Style.Font.Name = "Lora";
                    worksheet.Cells[currentRow, 1].Style.Font.Size = 10;
                    worksheet.Cells[currentRow, 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    worksheet.Cells[currentRow, 1].Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;

                    for (int i = 0; i < 3; i++)
                    {
                        worksheet.Cells[currentRow, 2].Value = volumeRanges[i];
                        
                        // Get data for current month
                        var currentData = data.ReportByBrand.ContainsKey(brand) && data.ReportByBrand[brand].ContainsKey(currentMonth)
                            ? data.ReportByBrand[brand][currentMonth].FirstOrDefault(x => x.TopRange == TopRange.Top6ToTop10 && x.VolumeRange == volumeEnums[i])
                            : null;

                        // Get data for previous month
                        var previousData = data.ReportByBrand.ContainsKey(brand) && data.ReportByBrand[brand].ContainsKey(previousMonth)
                            ? data.ReportByBrand[brand][previousMonth].FirstOrDefault(x => x.TopRange == TopRange.Top6ToTop10 && x.VolumeRange == volumeEnums[i])
                            : null;

                        worksheet.Cells[currentRow, 3].Value = currentData?.KeyWords ?? 0;
                        worksheet.Cells[currentRow, 4].Value = currentData?.Domains ?? 0;
                        worksheet.Cells[currentRow, 5].Value = currentData?.Count ?? 0;
                        worksheet.Cells[currentRow, 6].Value = previousData?.KeyWords ?? 0;
                        worksheet.Cells[currentRow, 7].Value = previousData?.Domains ?? 0;
                        worksheet.Cells[currentRow, 8].Value = previousData?.Count ?? 0;

                        // Calculate percentage changes
                        var keywordChange = CalculatePercentageChange(previousData?.KeyWords ?? 0, currentData?.KeyWords ?? 0);
                        var domainChange = CalculatePercentageChange(previousData?.Domains ?? 0, currentData?.Domains ?? 0);
                        var countChange = CalculatePercentageChange(previousData?.Count ?? 0, currentData?.Count ?? 0);

                        worksheet.Cells[currentRow, 9].Value = keywordChange;
                        worksheet.Cells[currentRow, 10].Value = domainChange;
                        worksheet.Cells[currentRow, 11].Value = countChange;

                        // Apply styling for data rows
                        for (int col = 1; col <= 11; col++)
                        {
                            worksheet.Cells[currentRow, col].Style.Font.Name = "Lora";
                            worksheet.Cells[currentRow, col].Style.Font.Size = 10;
                            worksheet.Cells[currentRow, col].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                            worksheet.Cells[currentRow, col].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                        }

                        // Apply color formatting for percentage changes
                        ApplyPercentageChangeFormatting(worksheet, currentRow, 9, keywordChange);
                        ApplyPercentageChangeFormatting(worksheet, currentRow, 10, domainChange);
                        ApplyPercentageChangeFormatting(worksheet, currentRow, 11, countChange);

                        currentRow++;
                    }

                                        // Total traffic row
                    worksheet.Cells[currentRow, 1, currentRow, 2].Merge = true;
                    worksheet.Cells[currentRow, 1].Value = "Tổng traffic";
                    worksheet.Cells[currentRow, 1].Style.Font.Name = "Lora";
                    worksheet.Cells[currentRow, 1].Style.Font.Size = 10;
                    worksheet.Cells[currentRow, 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    worksheet.Cells[currentRow, 1].Style.Font.Bold = true;

                    // Calculate totals
                    var currentTotal = data.TotalByBrandTotal.ContainsKey(brand) && data.TotalByBrandTotal[brand].ContainsKey(currentMonth)
                        ? data.TotalByBrandTotal[brand][currentMonth] : new TotalCell();
                    var previousTotal = data.TotalByBrandTotal.ContainsKey(brand) && data.TotalByBrandTotal[brand].ContainsKey(previousMonth)
                        ? data.TotalByBrandTotal[brand][previousMonth] : new TotalCell();

                                    // Leave cells empty for user to calculate manually
                // worksheet.Cells[currentRow, 3].Value = currentTotal.TotalKeyWord;
                // worksheet.Cells[currentRow, 4].Value = currentTotal.TotalDomain;
                // worksheet.Cells[currentRow, 5].Value = currentTotal.CountAll;
                // worksheet.Cells[currentRow, 6].Value = previousTotal.TotalKeyWord;
                // worksheet.Cells[currentRow, 7].Value = previousTotal.TotalDomain;
                // worksheet.Cells[currentRow, 8].Value = previousTotal.CountAll;

                    var totalKeywordChange = CalculatePercentageChange(previousTotal.TotalKeyWord, currentTotal.TotalKeyWord);
                    var totalDomainChange = CalculatePercentageChange(previousTotal.TotalDomain, currentTotal.TotalDomain);
                    var totalCountChange = CalculatePercentageChange(previousTotal.CountAll, currentTotal.CountAll);

                // worksheet.Cells[currentRow, 9].Value = totalKeywordChange;
                // worksheet.Cells[currentRow, 10].Value = totalDomainChange;
                // worksheet.Cells[currentRow, 11].Value = totalCountChange;

                                    // Apply styling for total row
                for (int col = 1; col <= 11; col++)
                {
                    worksheet.Cells[currentRow, col].Style.Font.Name = "Lora";
                    worksheet.Cells[currentRow, col].Style.Font.Size = 10;
                    worksheet.Cells[currentRow, col].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                    worksheet.Cells[currentRow, col].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    worksheet.Cells[currentRow, col].Style.Font.Bold = true;
                }

                // Apply color formatting for percentage changes - commented out since values are empty
                ApplyPercentageChangeFormatting(worksheet, currentRow, 9, totalKeywordChange);
                ApplyPercentageChangeFormatting(worksheet, currentRow, 10, totalDomainChange);
                ApplyPercentageChangeFormatting(worksheet, currentRow, 11, totalCountChange);

                                    // Total keyword row
                currentRow++;
                worksheet.Cells[currentRow, 1, currentRow, 2].Merge = true;
                worksheet.Cells[currentRow, 1].Value = "Tổng keyword";
                worksheet.Cells[currentRow, 1].Style.Font.Name = "Lora";
                worksheet.Cells[currentRow, 1].Style.Font.Size = 10;
                worksheet.Cells[currentRow, 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                worksheet.Cells[currentRow, 1].Style.Font.Bold = true;

                                    // Leave cells empty for user to calculate manually
                worksheet.Cells[currentRow, 3].Value = currentTotal.TotalKeyWord;
                worksheet.Cells[currentRow, 6].Value = previousTotal.TotalKeyWord;
                worksheet.Cells[currentRow, 9].Value = totalKeywordChange;

                                    // Apply styling for total keyword row
                for (int col = 1; col <= 11; col++)
                {
                    worksheet.Cells[currentRow, col].Style.Font.Name = "Lora";
                    worksheet.Cells[currentRow, col].Style.Font.Size = 10;
                    worksheet.Cells[currentRow, col].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                    worksheet.Cells[currentRow, col].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    worksheet.Cells[currentRow, col].Style.Font.Bold = true;
                }

                // Apply color formatting for percentage change - commented out since values are empty
                    ApplyPercentageChangeFormatting(worksheet, currentRow, 9, totalKeywordChange);

                    currentRow += 2; // Add space between brands
                }

                // Auto-fit columns
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                // Set column widths
                worksheet.Column(1).Width = 10;
                worksheet.Column(2).Width = 25;
                for (int i = 3; i <= 11; i++)
                {
                    worksheet.Column(i).Width = 12;
                }

                response.Data = excel.GetAsByteArray();
                response.Status = true;
                return response;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.Status = false;
                return response;
            }
        }

        private string CalculatePercentageChange(int oldValue, int newValue)
        {
            if (oldValue == 0)
            {
                return newValue > 0 ? "N/A" : "0.00%";
            }

            var change = ((double)(newValue - oldValue) / oldValue) * 100;
            return $"{change:F2}%";
        }

        private void ApplyPercentageChangeFormatting(OfficeOpenXml.ExcelWorksheet worksheet, int row, int col, string percentageChange)
        {
            if (string.IsNullOrEmpty(percentageChange) || percentageChange == "N/A" || percentageChange == "0.00%")
            {
                return;
            }

            // Parse the percentage to determine if it's positive or negative
            if (percentageChange.Contains("-"))
            {
                // Negative change - red and bold
                worksheet.Cells[row, col].Style.Font.Color.SetColor(System.Drawing.Color.Red);
                worksheet.Cells[row, col].Style.Font.Bold = true;
            }
            else if (percentageChange != "0.00%")
            {
                // Positive change - green and bold
                worksheet.Cells[row, col].Style.Font.Color.SetColor(System.Drawing.Color.Green);
                worksheet.Cells[row, col].Style.Font.Bold = true;
            }
        }
    
        private Dictionary<string, Dictionary<int, int>> UpdateDataToDictionary(IEnumerable<GroupResponseByResultAndRankDto> data)
        { 
            var result = new Dictionary<string, Dictionary<int, int>>();

            foreach (var item in data)
            {
                if (!result.ContainsKey(item.Result))
                {
                    result[item.Result] = new Dictionary<int, int>(){
                        {1, 0},
                        {2, 0},
                        {3, 0},
                        {4, 0},
                        {5, 0},
                        {6, 0},
                        {7, 0},
                        {8, 0},
                        {9, 0},
                        {10, 0},
                    };
                }
                result[item.Result][item.RankGroup] = item.TimesOnTop;
            }
            return result;
        }
    }

    public static class IntExtensions
    {
        public static string ToRoman(this int number)
        {
            if (number < 1) return string.Empty;
            if (number >= 1000) return "M" + ToRoman(number - 1000);
            if (number >= 900) return "CM" + ToRoman(number - 900);
            if (number >= 500) return "D" + ToRoman(number - 500);
            if (number >= 400) return "CD" + ToRoman(number - 400);
            if (number >= 100) return "C" + ToRoman(number - 100);
            if (number >= 90) return "XC" + ToRoman(number - 90);
            if (number >= 50) return "L" + ToRoman(number - 50);
            if (number >= 40) return "XL" + ToRoman(number - 40);
            if (number >= 10) return "X" + ToRoman(number - 10);
            if (number >= 9) return "IX" + ToRoman(number - 9);
            if (number >= 5) return "V" + ToRoman(number - 5);
            if (number >= 4) return "IV" + ToRoman(number - 4);
            if (number >= 1) return "I" + ToRoman(number - 1);
            return string.Empty;
        }
    }

    public class VolumeChartDataComparer : IEqualityComparer<VolumeChartData>
    {
        public bool Equals(VolumeChartData x, VolumeChartData y)
        {
            if (ReferenceEquals(x, y)) return true;
            if (x is null || y is null) return false;
            return x.ResultGroup == y.ResultGroup;
        }

        public int GetHashCode(VolumeChartData obj)
        {
            return obj.ResultGroup?.GetHashCode() ?? 0;
        }
    }




}
using Application.KeywordRankings;
using Contract.Base;
using Contract.KeywordRankings;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/keyword-ranking/")]
    public class KeywordRankingController : ControllerBase
    {
        private readonly KeywordRankingService _keywordRankingService;

        public KeywordRankingController(KeywordRankingService keywordRankingService) => _keywordRankingService = keywordRankingService;

        [HttpPost]
        [Route("get-list")]
        public async Task<ResponseHttpBaseList<KeywordRankingWithPicDto>> GetList(KeywordRankingFilter filter)
        {
            return await _keywordRankingService.GetListWithPicAsync(filter);
        }

        [HttpPost]
        [Route("import-excel")]
        public async Task<ResponseHttpBaseBool> ImportExcel(KeywordRankingImportRequest input)
        {
            return await _keywordRankingService.ImportExcelNewAsync(input);
        }

        [HttpPost]
        [Route("get-report-keyword-ranking")]
        public async Task<ResponseHttpBase<KeywordRankingReportResponseDto>> GetReportKeywordRanking(KeywordRankingFilter filter)
        {
            return await _keywordRankingService.GetReportRankingAsync(filter);
        }

        [HttpPost]
        [Route("get-report-keyword-ranking-detail")]
        public async Task<ResponseHttpBase<SeoStatRow>> GetReportKeywordRankingDetail(KeywordRankingFilter filter)
        {
            return await _keywordRankingService.GetReportRankingDetailAsync(filter);
        }
        [HttpPost]
        [Route("get-report-keyword-ranking-detail-bod")]
        public async Task<ResponseHttpBase<SeoStatRow>> GetReportKeywordRankingDetailBOD(KeywordRankingFilter filter)
        {
            return await _keywordRankingService.GetReportRankingDetailBODAsync(filter);
        }

        [HttpPost]
        [Route("get-summary-report-keyword-ranking")]
        public async Task<ResponseHttpBase<KeywordSumarySeoReportDto>> GetSummaryReportKeywordRanking(KeywordRankingFilter filter)
        {
            return await _keywordRankingService.GetSummaryReportAsync(filter);
        }


        [HttpPost]
        [Route("get-report-keyword-ranking-by-pic")]
        public async Task<ResponseHttpBaseList<KeywordRankingReportDto>> GetReportRankingByPicAsync(KeywordRankingFilter filter)
        {
            return await _keywordRankingService.GetReportRankingByPicAsync(filter);
        }

        [HttpPost]
        [Route("delete-data-of-current-month")]
        public async Task<ResponseHttpBaseBool> DeleteDataOfCurrentMonth()
        {
            return await _keywordRankingService.DeleteDataOfCurrentMonthAsync();
        }


        [HttpPost]
        [Route("get-seo-performance-report")]
        public async Task<ResponseHttpBase<KeywordSeoPerformanceReportDto>> GetSeoPerformanceReport(KeywordRankingFilter filter)
        {
            return await _keywordRankingService.SEOPerformanceReportAsync(filter);
        }

        [HttpPost]
        [Route("export-excel-report-ranking-detail")]
        public async Task<IActionResult> ExportExcelReportRankingDetail(KeywordRankingFilter filter)
        {
            var result = await _keywordRankingService.ExportExcelReportRankingDetailAsync(filter);
            
            if (!result.Status)
            {
                return BadRequest(result.Message);
            }

            var fileName = $"SEO_Performance_Report_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            return File(result.Data, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
    }
}

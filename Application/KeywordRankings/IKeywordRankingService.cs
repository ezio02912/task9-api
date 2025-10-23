using Contract.Base;
using Contract.KeywordRankings;

namespace Application.KeywordRankings
{
    public interface IKeywordRankingService
    {
        Task<ResponseHttpBaseList<KeywordRankingDto>> GetListAsync(KeywordRankingFilter filter);
        Task<ResponseHttpBaseList<KeywordRankingWithPicDto>> GetListWithPicAsync(KeywordRankingFilter filter);
        Task<ResponseHttpBase<KeywordRankingReportResponseDto>> GetReportRankingAsync(KeywordRankingFilter filter);
        Task<ResponseHttpBaseList<KeywordRankingReportDto>> GetReportRankingByPicAsync(KeywordRankingFilter filter);
        Task<ResponseHttpBase<KeywordSumarySeoReportDto>> GetSummaryReportAsync(KeywordRankingFilter filter);
        Task<ResponseHttpBase<SeoStatRow>> GetReportRankingDetailAsync(KeywordRankingFilter filter);
        Task<ResponseHttpBaseBool> ImportExcelNewAsync(KeywordRankingImportRequest req);
        Task<ResponseHttpBaseBool> DeleteDataOfCurrentMonthAsync();


        Task<ResponseHttpBase<KeywordSeoPerformanceReportDto>> SEOPerformanceReportAsync(KeywordRankingFilter filter);



        Task<ResponseHttpBase<byte[]>> ExportExcelReportRankingDetailAsync(KeywordRankingFilter filter);

    }
}
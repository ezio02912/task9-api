using Contract.Base;
using Contract.Keywords;

namespace Application.Keywords
{
    public interface IKeywordMonthlyMetricService
    {
        Task<ResponseHttpBaseList<KeywordMonthlyMetricDto>> GetListAsync(long keywordId);
        Task<ResponseHttpBase<KeywordMonthlyMetricDto>> UpsertAsync(CreateUpdateKeywordMonthlyMetricDto input);
        Task<ResponseHttpBaseBool> DeleteAsync(long keywordId, string yearMonth);
        Task<ResponseHttpBaseBool> ImportExcelAsync(ImportRequestBase req);
    }
}



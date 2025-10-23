using Contract.Base;
using Contract.Keywords;

namespace Application.Keywords
{
    public interface IKeywordService
    {
        Task<ResponseHttpBaseList<KeywordDto>> GetListAsync(KeywordFilterDto filter);
        Task<ResponseHttpBaseList<KeywordWithUserCountDto>> GetListWithUserCountAsync(KeywordFilterDto filter);
        Task<ResponseHttpBase<KeywordDto>> GetByIdAsync(long id);
        Task<ResponseHttpBase<KeywordDto>> CreateAsync(CreateUpdateKeywordDto input);
        Task<ResponseHttpBase<KeywordDto>> UpdateAsync(long id, CreateUpdateKeywordDto input);
        Task<ResponseHttpBaseBool> DeleteAsync(long id);
        Task<ResponseHttpBaseBool> ImportExcelAsync(ImportRequestBase req);
    }
}



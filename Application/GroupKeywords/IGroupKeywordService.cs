using Contract.Base;
using Contract.GroupKeywords;

namespace Application.GroupKeywords
{
    public interface IGroupKeywordService
    {
        Task<ResponseHttpBaseList<GroupKeywordDto>> GetListAsync(int groupId=0);
        Task<ResponseHttpBaseBool> ImportExcelAsync(ImportRequestBase req);
    }
}
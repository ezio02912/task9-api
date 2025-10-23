using Contract.Base;
using Contract.Groups;

namespace Application.Groups
{
    public interface IGroupService
    {
        Task<ResponseHttpBaseList<GroupDto>> GetListAsync(int brandId=0);
        Task<ResponseHttpBaseBool> ImportExcelAsync(ImportRequestBase req);
    }
}
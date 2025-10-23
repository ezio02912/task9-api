using Contract.Base;
using Contract.PicDomainAssignments;

namespace Application.PicDomainAssignments
{
    public interface IPicDomainAssignmentService
    {
        Task<ResponseHttpBaseList<string>> GetPicListAsync(string picName);
        Task<ResponseHttpBaseList<PicDomainAssignmentDto>> GetListAsync(PicDomainAssignmentFilter filter);
        Task<ResponseHttpBaseBool> ImportExcelAsync(PicDomainAssignmentImportRequest req);
    }
}
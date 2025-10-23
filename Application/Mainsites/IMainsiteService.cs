using Contract.Base;
using Contract.Mainsites;

namespace Application.Mainsites
{
    public interface IMainsiteService
    {
        //CRUD
        Task<ResponseHttpBaseList<MainsiteDto>> GetListAsync(FilterPagingBase filter);
        Task<ResponseHttpBase<MainsiteDto>> GetAsync(int id);
        Task<ResponseHttpBaseBool> CreateAsync(MainsiteDto dto);
        Task<ResponseHttpBaseBool> UpdateAsync(MainsiteDto dto);
        Task<ResponseHttpBaseBool> DeleteAsync(int id);
    }
}
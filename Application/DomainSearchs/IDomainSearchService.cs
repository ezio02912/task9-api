using Contract.DomainSearchs;
using Contract;

namespace Application.DomainSearchs
{
    /// <summary>
    /// Interface for DomainSearch service operations
    /// </summary>
    public interface IDomainSearchService
    {
        Task<ApiResponseBase<List<DomainSearchDto>>> GetListAsync(DomainSearchFilterDto filter);
        Task<ApiResponseBase<DomainSearchDto>> GetByIdAsync(int id);
        Task<ApiResponseBase<DomainSearchDto>> CreateAsync(CreateUpdateDomainSearchDto input);
        Task<ApiResponseBase<bool>> CreateListAsync(List<CreateUpdateDomainSearchDto> input);
        Task<ApiResponseBase<bool>> UpdateAsync(int id, CreateUpdateDomainSearchDto input);
        Task<ApiResponseBase<bool>> DeleteAsync(int id);
    }
}

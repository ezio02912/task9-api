using Contract.DomainCheckDailys;
using Contract;

namespace Application.DomainCheckDailys
{
    /// <summary>
    /// Interface for DomainCheckDaily service operations
    /// </summary>
    public interface IDomainCheckDailyService
    {
        Task<ApiResponseBase<List<DomainCheckDailyDto>>> GetListAsync(DomainCheckDailyFilterDto filter);
        Task<ApiResponseBase<DomainCheckDailyDto>> GetByIdAsync(int id);
        Task<ApiResponseBase<DomainCheckDailyDto>> CreateAsync(CreateUpdateDomainCheckDailyDto input);
        Task<ApiResponseBase<bool>> CreateListAsync(List<CreateUpdateDomainCheckDailyDto> input);
        Task<ApiResponseBase<bool>> UpdateAsync(int id, CreateUpdateDomainCheckDailyDto input);
        Task<ApiResponseBase<bool>> DeleteAsync(int id);
    }
}

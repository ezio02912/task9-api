using System.Collections.Generic;
using System.Threading.Tasks;
using Contract;

namespace Contract.SeoKpiWeights
{
    public interface ISeoKpiWeightService
    {
        Task<ApiResponseBase<SeoKpiWeightDto>> CreateAsync(CreateUpdateSeoKpiWeightDto input);
        Task<ApiResponseBase<SeoKpiWeightDto>> UpdateAsync(CreateUpdateSeoKpiWeightDto input, int id);
        Task<ApiResponseBase<bool>> DeleteAsync(int id);
        Task<ApiResponseBase<List<SeoKpiWeightDto>>> GetListAsync();
    }
}



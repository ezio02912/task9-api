using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Contract.IssuingAgencys
{
    public interface I_IssuingAgencyService
    {
        Task< IssuingAgencyDto> CreateAsync(CreateUpdateIssuingAgencyDto input);
        Task< IssuingAgencyDto> UpdateAsync(CreateUpdateIssuingAgencyDto input,int id);
        Task DeleteAsync(int id);
        Task<List<IssuingAgencyDto>> GetListAsync();
    }
}
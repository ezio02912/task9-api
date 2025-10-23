using System.Collections.Generic;
using System.Threading.Tasks;
using Application.SeoKpiWeights;
using Contract;
using Contract.SeoKpiWeights;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/seo-kpi-weight/")]
    [Authorize]
    public class SeoKpiWeightController : ControllerBase
    {
        private readonly SeoKpiWeightService _service;

        public SeoKpiWeightController(SeoKpiWeightService service)
        {
            _service = service;
        }

        [HttpPost]
        [Route("create")]
        public async Task<ApiResponseBase<SeoKpiWeightDto>> CreateAsync(CreateUpdateSeoKpiWeightDto input)
        {
            return await _service.CreateAsync(input);
        }

        [HttpPut]
        [Route("update/{id}")]
        public async Task<ApiResponseBase<SeoKpiWeightDto>> UpdateAsync(CreateUpdateSeoKpiWeightDto input, int id)
        {
            return await _service.UpdateAsync(input, id);
        }

        [HttpDelete]
        [Route("delete/{id}")]
        public async Task<ApiResponseBase<bool>> DeleteAsync(int id)
        {
            return await _service.DeleteAsync(id);
        }

        [HttpPost]
        [Route("get-list")]
        public async Task<ApiResponseBase<List<SeoKpiWeightDto>>> GetListAsync()
        {
            return await _service.GetListAsync();
        }
    }
}



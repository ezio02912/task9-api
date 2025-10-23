using Application;
using Contract.Base;
using Contract;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/facebook-group/")]
    public class FacebookGroupController : ControllerBase
    {
        private readonly FacebookGroupService _facebookGroupService;

        public FacebookGroupController(FacebookGroupService facebookGroupService) => _facebookGroupService = facebookGroupService;

        [HttpPost]
        [AllowAnonymous]
        [Route("get-list")]
        public async Task<ApiResponseBase<List<FacebookGroupDto>>> GetList(BaseFilterPagingDto? filter)
        {
            var response = new ApiResponseBase<List<FacebookGroupDto>>();
            response = await _facebookGroupService.GetListAsync(filter);
            return response;
        }

        [HttpPost]
        [Route("create")]
        public async Task<ApiResponseBase<FacebookGroupDto>> Create(FacebookGroupDto dto)
        {
            return await _facebookGroupService.CreateAsync(dto);
        }

        [HttpGet]
        [Route("get-by-id/{id}")]
        public async Task<ApiResponseBase<FacebookGroupDto>> GetById(int id)
        {
            return await _facebookGroupService.GetByIdAsync(id);
        }
        
        [HttpPut]
        [Route("update/{id}")]
        public async Task<ApiResponseBase<bool>> Update(int id, FacebookGroupDto dto)
        {
            return await _facebookGroupService.UpdateAsync(id, dto);
        }
        
        [HttpDelete]
        [Route("delete/{id}")]
        public async Task<ApiResponseBase<bool>> Delete(int id)
        {
            return await _facebookGroupService.DeleteAsync(id);
        }

    }
}

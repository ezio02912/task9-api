using Application.Mainsites;
using Contract.Base;
using Contract.Mainsites;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/mainsite/")]
    public class MainsiteController : ControllerBase
    {
        private readonly MainsiteService _mainsiteService;

        public MainsiteController(MainsiteService mainsiteService) => _mainsiteService = mainsiteService;

        [HttpPost]
        [Route("get-list")]
        public async Task<ResponseHttpBaseList<MainsiteDto>> GetList(FilterPagingBase  filter)
        {
            return await _mainsiteService.GetListAsync(filter);
        }

        [HttpGet]
        [Route("get-by-id")]
        public async Task<ResponseHttpBase<MainsiteDto>> GetById(int id)
        {
            return await _mainsiteService.GetAsync(id);
        }

        [HttpPost]
        [Route("create")]
        public async Task<ResponseHttpBaseBool> Create(MainsiteDto dto)
        {
            return await _mainsiteService.CreateAsync(dto);
        }

        [HttpPut]
        [Route("update")]
        public async Task<ResponseHttpBaseBool> Update(MainsiteDto dto)
        {
            return await _mainsiteService.UpdateAsync(dto);
        }

        [HttpDelete]
        [Route("delete/{id}")]
        public async Task<ResponseHttpBaseBool> Delete(int id)
        {
            return await _mainsiteService.DeleteAsync(id);
        }
    }
}

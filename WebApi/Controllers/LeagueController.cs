using Application.Leagues;
using Contract.Base;
using Contract.Leagues;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/league/")]
    public class LeagueController : ControllerBase
    {
        private readonly LeagueService _LeagueService;
        public LeagueController(LeagueService LeagueService) => _LeagueService = LeagueService;

        [HttpPost]
        [Route("get-list")]
        public async Task<ResponseHttpBaseList<LeagueDto>> GetList(LeagueFilter filter)
        {
            return await _LeagueService.GetListAsync(filter);
        }

        [HttpGet]
        [Route("get-list-active")]
        [AllowAnonymous]
        public async Task<ResponseHttpBase<string>> GetListActive()
        {
            return await _LeagueService.GetListActiveAsync();
        }

        [HttpGet]
        [Route("get-by-id/{id}")]
        public async Task<ResponseHttpBase<LeagueDto>> GetById(int id)
        {
            return await _LeagueService.GetByIdAsync(id);
        }
        
        [HttpPost]
        [Route("create")]
        public async Task<ResponseHttpBase<bool>> Create(LeagueDto dto)
        {
            return await _LeagueService.CreateAsync(dto);
        }
        
        [HttpPut]
        [Route("update/{id}")]
        public async Task<ResponseHttpBase<bool>> Update(int id, LeagueDto dto)
        {
            return await _LeagueService.UpdateAsync(id, dto);
        }
        
        [HttpDelete]
        [Route("delete/{id}")]
        public async Task<ResponseHttpBase<bool>> Delete(int id)
        {
            return await _LeagueService.DeleteAsync(id);
        }
        
    }
}

using Application.FootballSchedules;
using Contract.FootballSchedules;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    
    [ApiController]
    [Route("api/football-schedule/")]
    [AllowAnonymous]
    public class FootballScheduleController : IFootballScheduleService
    {
        private FootballScheduleService _footballScheduleService;
        public FootballScheduleController(FootballScheduleService footballScheduleService)
        {
            _footballScheduleService = footballScheduleService;
        }
        [HttpGet]
        public async Task<List<FootballScheduleDto>> GetListAsync()
        {
            return await _footballScheduleService.GetListAsync();
        }
    }
}
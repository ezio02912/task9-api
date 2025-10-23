using Contract.FootballSchedules;
using Domain.FootballSchedules;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.FootballSchedules;
using Volo.Abp.DependencyInjection;

namespace Application.FootballSchedules
{
    public class FootballScheduleService : ServiceBase,IFootballScheduleService,ITransientDependency
    {
       private readonly FootballScheduleRepository _footballScheduleRepository;

        public FootballScheduleService(FootballScheduleRepository footballScheduleRepository)
        {
            _footballScheduleRepository = footballScheduleRepository;
        }

        public async Task<List<FootballScheduleDto>> GetListAsync()
        {
            var footballSchedules = await _footballScheduleRepository.GetQueryable().
                OrderByDescending(x=>x.Date).ToListAsync();
            return ObjectMapper.Map<List<FootballSchedule>, List<FootballScheduleDto>>(footballSchedules);
        }
    }
}
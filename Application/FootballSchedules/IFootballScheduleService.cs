using Contract.FootballSchedules;
namespace Application.FootballSchedules
{
    public interface IFootballScheduleService
    {
        Task<List<FootballScheduleDto>> GetListAsync();
    }
}
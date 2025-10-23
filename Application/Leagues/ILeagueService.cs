using Contract.Base;
using Contract.Leagues;

namespace Application.Leagues
{
    public interface ILeagueService
    {
        Task<ResponseHttpBaseList<LeagueDto>> GetListAsync(LeagueFilter filter);
        Task<ResponseHttpBase<string>> GetListActiveAsync();
        Task<ResponseHttpBase<LeagueDto>> GetByIdAsync(int id);
        Task<ResponseHttpBase<bool>> CreateAsync(LeagueDto dto);
        Task<ResponseHttpBase<bool>> UpdateAsync(int id, LeagueDto dto);
        Task<ResponseHttpBase<bool>> DeleteAsync(int id);
    }
}
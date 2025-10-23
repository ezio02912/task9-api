using Contract.Base;
using Contract.Leagues;
using Domain.Leagues;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.Leagues;
using Volo.Abp.DependencyInjection;

namespace Application.Leagues
{
    public class LeagueService : ServiceBase, ILeagueService,ITransientDependency
    {
        private readonly LeagueRepository _LeagueRepository;

        public LeagueService(LeagueRepository LeagueRepository) => 
        (_LeagueRepository) = (LeagueRepository);
        
        public async Task<ResponseHttpBaseList<LeagueDto>> GetListAsync(LeagueFilter filter)
        {
            var dataList = new ResponseHttpBaseList<LeagueDto>();
            try
            {
                var query = _LeagueRepository.GetQueryable().Where(x => 
                string.IsNullOrEmpty(filter.Name) ? true : x.Name.Contains(filter.Name) &&
                string.IsNullOrEmpty(filter.Country) ? true : x.Country.Contains(filter.Country) &&
                string.IsNullOrEmpty(filter.Type) ? true : x.Type.Contains(filter.Type) &&
                filter.LeagueId == null ? true : x.LeagueId == filter.LeagueId);
                query = query.OrderBy(x => x.Name);
                dataList.Total = await query.CountAsync();
                dataList.Data = await query.Skip(filter.Skip).Take(filter.Take).Select(x => new LeagueDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Country = x.Country,
                    Type = x.Type,
                    Active = x.Active,
                    LeagueId = x.LeagueId
                }).ToListAsync();
                return dataList;
            }
            catch (Exception ex)
            {
                dataList.Message = ex.Message;
                return dataList;
            }
        }
        public async Task<ResponseHttpBase<string>> GetListActiveAsync()
        {
            var dataList = new ResponseHttpBase<string>();
            try
            {
                var query = _LeagueRepository.GetQueryable().Where(x => x.Active == true);
                var res = await query.Select(x=>x.LeagueId).Distinct().ToListAsync();
                dataList.Data = string.Join("-", res.Select(x=>x.ToString()));
                return dataList;
            }
            catch (Exception ex)
            {
                dataList.Message = ex.Message;
                return dataList;
            }
        }
        

        public async Task<ResponseHttpBase<LeagueDto>> GetByIdAsync(int id)
        {
            var data = new ResponseHttpBase<LeagueDto>();
            try
            {
                var query = _LeagueRepository.GetQueryable();
                data.Data = await query.Select(x => new LeagueDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Country = x.Country,
                    Active = x.Active,
                    LeagueId = x.LeagueId
                }).FirstOrDefaultAsync();
                return data;
            }
            catch (Exception ex)
            {
                data.Message = ex.Message;
                return data;
            }
        }
        
        public async Task<ResponseHttpBase<bool>> CreateAsync(LeagueDto dto)
        {
            var data = new ResponseHttpBase<bool>();
            try
            {
                var entity = new League
                {
                    Name = dto.Name,
                    Country = dto.Country,
                    Active = dto.Active,
                    LeagueId = dto.LeagueId
                };
                await _LeagueRepository.AddAsync(entity);
                data.Data = true;
                return data;
            }
            catch (Exception ex)
            {
                data.Data = false;
                data.Message = ex.Message;
                return data;
            }
        }
        
        public async Task<ResponseHttpBase<bool>> UpdateAsync(int id, LeagueDto dto)
        {
            var data = new ResponseHttpBase<bool>();
            try
            {
                var entity = await _LeagueRepository.GetAsync(x=>x.Id == id);
                if (entity == null)
                {
                    data.Message = "League not found";
                    return data;
                }
                entity.Name = dto.Name;
                entity.Country = dto.Country;
                entity.Active = dto.Active;
                entity.LeagueId = dto.LeagueId;
                await _LeagueRepository.UpdateAsync(entity);
                data.Data = true;
                return data;
            }
            catch (Exception ex)
            {
                data.Data = false;
                data.Message = ex.Message;
                return data;
            }
        }
        public async Task<ResponseHttpBase<bool>> DeleteAsync(int id)
        {
            var data = new ResponseHttpBase<bool>();
            try
            {
                var entity = await _LeagueRepository.GetAsync(x=>x.Id == id);
                if (entity == null)
                {
                    data.Message = "League not found";
                    return data;
                }
                 _LeagueRepository.Remove(entity);
                data.Data = true;
                return data;
            }
            catch (Exception ex)
            {
                data.Data = false;
                data.Message = ex.Message;
                return data;
            }
        }
    }
}
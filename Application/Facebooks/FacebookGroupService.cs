using Contract.Base;
using Contract;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository;
using Volo.Abp.DependencyInjection;
using Domain.Facebooks;
        
namespace Application
{
    public interface IFacebookGroupService
    {
        Task<ApiResponseBase<FacebookGroupDto>> CreateAsync(FacebookGroupDto facebookGroupDto);
        Task<ApiResponseBase<List<FacebookGroupDto>>> GetListAsync(BaseFilterPagingDto? filter);
        Task<ApiResponseBase<FacebookGroupDto>> GetByIdAsync(int id);
        Task<ApiResponseBase<bool>> UpdateAsync(int id, FacebookGroupDto facebookGroupDto);
        Task<ApiResponseBase<bool>> DeleteAsync(int id);
    }

    public class FacebookGroupService : ServiceBase, IFacebookGroupService,ITransientDependency
    {
        private readonly FacebookGroupRepository _facebookGroupRepository;

        public FacebookGroupService(FacebookGroupRepository facebookGroupRepository) => 
        (_facebookGroupRepository) = (facebookGroupRepository);
        
        public async Task<ApiResponseBase<FacebookGroupDto>> CreateAsync(FacebookGroupDto facebookGroupDto)
        {
            var dataList = new ApiResponseBase<FacebookGroupDto>();
            try
            {
                var facebookGroup = new FacebookGroup
                {
                    Name = facebookGroupDto.Name,
                    GroupUrl = facebookGroupDto.GroupUrl,
                    CreatedAt = DateTime.UtcNow
                };

                await _facebookGroupRepository.InsertAsync(facebookGroup);
                dataList.Data = facebookGroupDto ;
                return dataList;
            }
            catch (Exception ex)
            {
                dataList.Message = ex.Message;
                return dataList;
            }
        }
        public async Task<ApiResponseBase<List<FacebookGroupDto>>> GetListAsync(BaseFilterPagingDto? filter)
        {
            var dataList = new ApiResponseBase<List<FacebookGroupDto>>();
            try
            {

                var query = _facebookGroupRepository.GetQueryable().Where(x => 
                string.IsNullOrEmpty(filter.FilterText) ? true : (x.Name!.Contains(filter.FilterText) || x.GroupUrl!.Contains(filter.FilterText)));
                dataList.TotalItems  = await query.CountAsync();
                query = query.OrderByDescending(x => x.CreatedAt);
                dataList.Data = await query.Select(x => new FacebookGroupDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    GroupUrl = x.GroupUrl,
                    CreatedAt = x.CreatedAt,
                }).Skip(filter.Skip).Take(filter.Take).ToListAsync();
                return dataList;
            }
            catch (Exception ex)
            {
                dataList.Message = ex.Message;
                return dataList;
            }
        }
        public async Task<ApiResponseBase<FacebookGroupDto>> GetByIdAsync(int id)
        {
            var dataList = new ApiResponseBase<FacebookGroupDto>();
            try
            {
                var facebookGroup = await _facebookGroupRepository.GetAsync(x => x.Id == id);
                if (facebookGroup == null)
                {
                    dataList.Message = "Facebook group not found";
                    return dataList;
                }
                dataList.Data = new FacebookGroupDto
                {
                    Id = facebookGroup.Id,
                    Name = facebookGroup.Name,
                    GroupUrl = facebookGroup.GroupUrl,
                    CreatedAt = facebookGroup.CreatedAt
                };
                return dataList;
            }
            catch (Exception ex)
            {
                dataList.Message = ex.Message;
                return dataList;
            }
        }
        public async Task<ApiResponseBase<bool>> UpdateAsync(int id, FacebookGroupDto facebookGroupDto)
        {
            var dataList = new ApiResponseBase<bool>();
            try
            {
                var facebookGroup = await _facebookGroupRepository.GetAsync(x => x.Id == id);
                if (facebookGroup == null)
                {
                    dataList.Message = "Facebook group not found";
                    return dataList;
                }
                facebookGroup.Name = facebookGroupDto.Name;
                facebookGroup.GroupUrl = facebookGroupDto.GroupUrl;
                await _facebookGroupRepository.UpdateAsync(facebookGroup);
                dataList.Data = true;
                return dataList;
            }
            catch (Exception ex)
            {
                dataList.Message = ex.Message;
                return dataList;
            }
        }
        public async Task<ApiResponseBase<bool>> DeleteAsync(int id)
        {
            var dataList = new ApiResponseBase<bool>();
            try
            {
                var facebookGroup = await _facebookGroupRepository.GetAsync(x => x.Id == id);
                if (facebookGroup == null)
                {
                    dataList.Message = "Facebook group not found";
                    return dataList;
                }
                _facebookGroupRepository.Remove(facebookGroup);
                dataList.Data = true;
                return dataList;
            }
            catch (Exception ex)
            {
                dataList.Message = ex.Message;
                return dataList;
            }
        }
    }
}
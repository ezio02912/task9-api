using Contract.Base;
using Contract.Mainsites;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.Mainsites;
using Volo.Abp.DependencyInjection;
using AutoMapper;
using Domain.Mainsites;

namespace Application.Mainsites
{
    public class MainsiteService : ServiceBase, IMainsiteService,ITransientDependency
    {
        private readonly MainsiteRepository _mainsiteRepository;
        private readonly IMapper _mapper;

        public MainsiteService(MainsiteRepository mainsiteRepository, IMapper mapper) => 
        (_mainsiteRepository, _mapper) = (mainsiteRepository, mapper);
        
        public async Task<ResponseHttpBaseList<MainsiteDto>> GetListAsync(FilterPagingBase filter)
        {
            var dataList = new ResponseHttpBaseList<MainsiteDto>();
            try
            {
                var query = _mainsiteRepository.GetQueryable().
                   Where(x=> 
                       (!string.IsNullOrEmpty(filter.Text)  ? x.Domain.Contains(filter.Text) : true)
                   &&
                   (!string.IsNullOrEmpty(filter.CreatedBy)  ?!string.IsNullOrEmpty(x.CreatedBy) && x.CreatedBy.Contains(filter.CreatedBy) : true)
                   &&
                   (!string.IsNullOrEmpty(filter.UpdatedBy)  ?!string.IsNullOrEmpty(x.UpdatedBy) && x.UpdatedBy.Contains(filter.UpdatedBy) : true)
                   ).OrderByDescending(x=>x.CreatedAt);
                   
                dataList.Total = await query.CountAsync();
                dataList.Data = await query.Select(x => new MainsiteDto
                {
                    Id = x.Id,
                    Domain = x.Domain,
                    CreatedAt = x.CreatedAt,
                    CreatedBy = x.CreatedBy,
                    UpdatedAt = x.UpdatedAt,
                    UpdatedBy = x.UpdatedBy
                }).Skip(filter.Skip).Take(filter.Take).ToListAsync();
                return dataList;
            }
            catch (Exception ex)
            {
                dataList.Message = ex.Message;
                return dataList;
            }
        }


        public async Task<ResponseHttpBase<MainsiteDto>> GetAsync(int id)
        {
            var response = new ResponseHttpBase<MainsiteDto>();
            try
            {
                var data = await _mainsiteRepository.GetAsync(x=>x.Id == id);
                var dto = _mapper.Map<MainsiteDto>(data);
                response.Data = dto;
                return response;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                return response;
            }
        }

        public async Task<ResponseHttpBaseBool> CreateAsync(MainsiteDto dto)
        {   
            var response = new ResponseHttpBaseBool(){Data = true};
            try
            {
                var entity = _mapper.Map<Mainsite>(dto);
                await _mainsiteRepository.AddAsync(entity);
                return response;
            }
            catch (Exception ex)
            {
                response.Data = false;
                response.Message = ex.Message;
                return response;
            }
        }

        public async Task<ResponseHttpBaseBool> UpdateAsync(MainsiteDto dto)
        {
            var response = new ResponseHttpBaseBool(){Data = true};
            try
            {
                var entity = await _mainsiteRepository.GetAsync(x=>x.Id ==dto.Id);
                if (entity == null)
                {
                    response.Data = false;
                    response.Message = "Không tìm thấy Mainsite cần cập nhật";
                    return response;
                }

                entity.Domain = dto.Domain;
                entity.UpdatedAt = DateTime.Now;
                entity.UpdatedBy = dto.UpdatedBy;
                await _mainsiteRepository.UpdateAsync(entity);
                return response;
            }
            catch (Exception ex)
            {
                response.Data = false;
                response.Message = ex.Message;
                return response;
            }
        }   

        public async Task<ResponseHttpBaseBool> DeleteAsync(int id)
        {
            var response = new ResponseHttpBaseBool(){Data = true};
            try
            {
                var entity = await _mainsiteRepository.GetAsync(x=>x.Id == id);
                if (entity == null)
                {
                    response.Data = false;
                    response.Message = "Không tìm thấy Mainsite cần xoá";
                    return response;
                }

                _mainsiteRepository.Remove(entity);
                return response;
            }
            catch (Exception ex)
            {
                response.Data = false;
                response.Message = ex.Message;
                return response;
            }
        }
    }
}
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Contract;
using Contract.SeoKpiWeights;
using Domain.SeoKpiWeights;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.SeoKpiWeights;
using Volo.Abp.DependencyInjection;
using Core.Const;
using Core.Exceptions;
using System.Net;

namespace Application.SeoKpiWeights
{
    public class SeoKpiWeightService : ServiceBase, ISeoKpiWeightService, ITransientDependency
    {
        private readonly SeoKpiWeightRepository _repository;

        public SeoKpiWeightService(SeoKpiWeightRepository repository)
        {
            _repository = repository;
        }

        public async Task<ApiResponseBase<SeoKpiWeightDto>> CreateAsync(CreateUpdateSeoKpiWeightDto input)
        {
            var response = new ApiResponseBase<SeoKpiWeightDto>();
            try
            {
                var entity = ObjectMapper.Map<CreateUpdateSeoKpiWeightDto, SeoKpiWeight>(input);
                await _repository.AddAsync(entity);
                response.Data = ObjectMapper.Map<SeoKpiWeight, SeoKpiWeightDto>(entity);
                return response;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                return response;
            }
        }

        public async Task<ApiResponseBase<SeoKpiWeightDto>> UpdateAsync(CreateUpdateSeoKpiWeightDto input, int id)
        {
            var response = new ApiResponseBase<SeoKpiWeightDto>();
            try
            {
                var entity = await _repository.FirstOrDefaultAsync(x => x.Id == id);
                if (entity == null)
                {
                    throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
                }
                ObjectMapper.Map(input, entity);
                _repository.Update(entity);
                response.Data = ObjectMapper.Map<SeoKpiWeight, SeoKpiWeightDto>(entity);
                return response;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                return response;
            }
        }

        public async Task<ApiResponseBase<bool>> DeleteAsync(int id)
        {
            var response = new ApiResponseBase<bool>();
            try
            {
                var entity = await _repository.FirstOrDefaultAsync(x => x.Id == id);
                if (entity == null)
                {
                    throw new GlobalException(HttpMessage.NotFound, HttpStatusCode.BadRequest);
                }
                _repository.Remove(entity);
                response.Data = true;
                return response;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.Data = false;
                return response;
            }
        }

        public async Task<ApiResponseBase<List<SeoKpiWeightDto>>> GetListAsync()
        {
            var response = new ApiResponseBase<List<SeoKpiWeightDto>>();
            try
            {
                var items = await _repository.GetQueryable().OrderBy(x => x.Level).ThenBy(x => x.Ranking).ToListAsync();
                response.Data = ObjectMapper.Map<List<SeoKpiWeight>, List<SeoKpiWeightDto>>(items);
                response.TotalItems = response.Data?.Count;
                return response;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                return response;
            }
        }
    }
}



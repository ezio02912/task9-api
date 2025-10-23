using Contract;
using Contract.DomainCheckDailys;
using Domain.DomainCheckDailys;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.DomainCheckDailys;
using Volo.Abp.DependencyInjection;

namespace Application.DomainCheckDailys
{
    /// <summary>
    /// Service for managing DomainCheckDaily operations
    /// </summary>
    public class DomainCheckDailyService : ServiceBase, IDomainCheckDailyService, ITransientDependency
    {
        private readonly DomainCheckDailyRepository _domainCheckDailyRepository;

        public DomainCheckDailyService(DomainCheckDailyRepository domainCheckDailyRepository) =>
            (_domainCheckDailyRepository) = (domainCheckDailyRepository);

        public async Task<ApiResponseBase<List<DomainCheckDailyDto>>> GetListAsync(DomainCheckDailyFilterDto filter)
        {
            var dataList = new ApiResponseBase<List<DomainCheckDailyDto>>();
            try
            {
                var listDomain = new List<string>();
                if(!string.IsNullOrEmpty(filter.Domain))
                {
                    if(filter.Domain.Contains('\n'))
                    {
                        // remove https:// or http:// or  / end of domain   
                        listDomain.AddRange(filter.Domain.Split('\n').Select(x => x.Trim().Replace("https://", "").Replace("http://", "").Replace("/", "")));
                    }
                    else
                    {
                        listDomain.AddRange(filter.Domain.Split(" ").Select(x => x.Trim().Replace("https://", "").Replace("http://", "").Replace("/", "")));
                    }
                }

                var query = _domainCheckDailyRepository.GetQueryable().Where(x => 
                    listDomain.Count > 0 ? listDomain.Contains(x.Domain) : true
                    && !string.IsNullOrEmpty(filter.Type) ? x.Type.Contains(filter.Type) : true
                    && filter.IsMainsite.HasValue ? x.IsMainsite == filter.IsMainsite.Value : true
                    && filter.IsBold.HasValue ? x.IsBold == filter.IsBold.Value : true
                    && !string.IsNullOrEmpty(filter.Text) ? (
                         x.Type.Contains(filter.Text) || x.Domain.Contains(filter.Text)
                    ) : true
                );
                var totalCount = await query.CountAsync();
                dataList.Data = await query
                    .OrderByDescending(x => x.CreatedAt)
                    .Skip(filter.Skip)
                    .Take(filter.Take)
                    .Select(x => new DomainCheckDailyDto
                    {
                        Id = x.Id,
                        Domain = x.Domain,
                        Type = x.Type,
                        BackgroundColor = x.BackgroundColor,
                        TextColor = x.TextColor,
                        IsMainsite = x.IsMainsite,
                        IsBold = x.IsBold,
                        CreatedAt = x.CreatedAt,
                        UpdatedAt = x.UpdatedAt
                    }).ToListAsync();

                dataList.TotalItems = totalCount;
                return dataList;
            }
            catch (Exception ex)
            {
                dataList.Message = ex.Message;
                return dataList;
            }
        }

        public async Task<ApiResponseBase<DomainCheckDailyDto>> GetByIdAsync(int id)
        {
            var response = new ApiResponseBase<DomainCheckDailyDto>();
            try
            {
                var entity = await _domainCheckDailyRepository.FirstOrDefaultAsync(x => x.Id == id);
                if (entity == null)
                {
                    response.Message = "DomainCheckDaily not found";
                    return response;
                }

                response.Data = new DomainCheckDailyDto
                {
                    Id = entity.Id,
                    Domain = entity.Domain,
                    Type = entity.Type,
                    BackgroundColor = entity.BackgroundColor,
                    TextColor = entity.TextColor,
                    IsMainsite = entity.IsMainsite,
                    IsBold = entity.IsBold,
                    CreatedAt = entity.CreatedAt,
                    UpdatedAt = entity.UpdatedAt
                };
                return response;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                return response;
            }
        }

        public async Task<ApiResponseBase<DomainCheckDailyDto>> CreateAsync(CreateUpdateDomainCheckDailyDto input)
        {
            var response = new ApiResponseBase<DomainCheckDailyDto>();
            try
            {
                var entity = new DomainCheckDaily
                {
                    Domain = input.Domain,
                    Type = input.Type,
                    BackgroundColor = input.BackgroundColor,
                    TextColor = input.TextColor,
                    IsMainsite = input.IsMainsite,
                    IsBold = input.IsBold,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                await _domainCheckDailyRepository.InsertAsync(entity);

                response.Data = new DomainCheckDailyDto
                {
                    Id = entity.Id,
                    Domain = entity.Domain,
                    Type = entity.Type,
                    BackgroundColor = entity.BackgroundColor,
                    TextColor = entity.TextColor,
                    IsMainsite = entity.IsMainsite,
                    IsBold = entity.IsBold,
                    CreatedAt = entity.CreatedAt,
                    UpdatedAt = entity.UpdatedAt
                };
                return response;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                return response;
            }
        }

        public async Task<ApiResponseBase<bool>> CreateListAsync(List<CreateUpdateDomainCheckDailyDto> input)
        {
            var response = new ApiResponseBase<bool>();
            try
            {
                var listUpdate = new List<DomainCheckDaily>();
                var listAdd = new List<DomainCheckDaily>();

                //if item.Domain in of inputs exits then update else add
                foreach (var item in input)
                {
                    var entity = await _domainCheckDailyRepository.FirstOrDefaultAsync(x => x.Domain == item.Domain);
                    if (entity != null)
                    {
                        entity.Type = item.Type;
                        entity.BackgroundColor = item.BackgroundColor;
                        entity.TextColor = item.TextColor;
                        entity.IsMainsite = item.IsMainsite;
                        entity.IsBold = item.IsBold;
                        entity.UpdatedAt = DateTime.UtcNow;
                        listUpdate.Add(entity);
                    }
                    else
                    {
                        listAdd.Add(new DomainCheckDaily
                        {
                            Domain = item.Domain,   
                            Type = item.Type,
                            BackgroundColor = item.BackgroundColor,
                            TextColor = item.TextColor,
                            IsMainsite = item.IsMainsite,
                            IsBold = item.IsBold,
                            CreatedAt = DateTime.UtcNow,
                            UpdatedAt = DateTime.UtcNow
                        });
                    }
                }

                _domainCheckDailyRepository.UpdateRange(listUpdate);
                await _domainCheckDailyRepository.AddRangeAsync(listAdd);

                response.Data = true;
                return response;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                return response;
            }
        }

        public async Task<ApiResponseBase<bool>> UpdateAsync(int id, CreateUpdateDomainCheckDailyDto input)
        {
            var response = new ApiResponseBase<bool>();
            try
            {
                var entity = await _domainCheckDailyRepository.FirstOrDefaultAsync(x => x.Id == id);
                if (entity == null)
                {
                    response.Message = "DomainCheckDaily not found";
                    return response;
                }

                entity.Domain = input.Domain;
                entity.Type = input.Type;
                entity.BackgroundColor = input.BackgroundColor;
                entity.TextColor = input.TextColor;
                entity.IsMainsite = input.IsMainsite;
                entity.IsBold = input.IsBold;
                entity.UpdatedAt = DateTime.UtcNow;

                await _domainCheckDailyRepository.UpdateAsync(entity);

                response.Data = true;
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
                var entity = await _domainCheckDailyRepository.FirstOrDefaultAsync(x => x.Id == id);
                if (entity == null)
                {
                    response.Message = "DomainCheckDaily not found";
                    return response;
                }

                _domainCheckDailyRepository.Remove(entity);

                response.Data = true;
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
using Contract;
using Contract.DomainSearchs;
using Domain.DomainSearchs;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.DomainSearchs;
using Volo.Abp.DependencyInjection;

namespace Application.DomainSearchs
{
    /// <summary>
    /// Service for managing DomainSearch operations
    /// </summary>
    public class DomainSearchService : ServiceBase, IDomainSearchService, ITransientDependency
    {
        private readonly DomainSearchRepository _domainSearchRepository;

        public DomainSearchService(DomainSearchRepository domainSearchRepository) =>
            (_domainSearchRepository) = (domainSearchRepository);

        public async Task<ApiResponseBase<List<DomainSearchDto>>> GetListAsync(DomainSearchFilterDto filter)
        {
            var dataList = new ApiResponseBase<List<DomainSearchDto>>();
            try
            {
                var listDomain = new List<string>();//789club.today\ntaigame789.vip\ntai789club.co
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

                var query = _domainSearchRepository.GetQueryable().Where(x => 
                    listDomain.Count > 0 ? listDomain.Contains(x.Domain) : true
                    && !string.IsNullOrEmpty(filter.Team) ? x.Team.Contains(filter.Team) : true
                    && !string.IsNullOrEmpty(filter.Pic) ? x.Pic.Contains(filter.Pic) : true
                    && !string.IsNullOrEmpty(filter.Text) ? (
                         x.Team.Contains(filter.Text) || x.Domain.Contains(filter.Text) || x.Pic.Contains(filter.Text)
                    ) : true
                );
                var totalCount = await query.CountAsync();
                dataList.Data = await query
                    .OrderByDescending(x => x.CreatedAt)
                    .Skip(filter.Skip)
                    .Take(filter.Take)
                    .Select(x => new DomainSearchDto
                    {
                        Id = x.Id,
                        Domain = x.Domain,
                        Team = x.Team,
                        Pic = x.Pic,
                        BackgroundColorTeam = x.BackgroundColorTeam,
                        TextColorTeam = x.TextColorTeam,
                        BackgroundColorPic = x.BackgroundColorPic,
                        TextColorPic = x.TextColorPic,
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

        public async Task<ApiResponseBase<DomainSearchDto>> GetByIdAsync(int id)
        {
            var response = new ApiResponseBase<DomainSearchDto>();
            try
            {
                var entity = await _domainSearchRepository.FirstOrDefaultAsync(x => x.Id == id);
                if (entity == null)
                {
                    response.Message = "DomainSearch not found";
                    return response;
                }

                response.Data = new DomainSearchDto
                {
                    Id = entity.Id,
                    Domain = entity.Domain,
                    Team = entity.Team,
                    Pic = entity.Pic,
                    BackgroundColorTeam = entity.BackgroundColorTeam,
                    TextColorTeam = entity.TextColorTeam,
                    BackgroundColorPic = entity.BackgroundColorPic,
                    TextColorPic = entity.TextColorPic,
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

        public async Task<ApiResponseBase<DomainSearchDto>> CreateAsync(CreateUpdateDomainSearchDto input)
        {
            var response = new ApiResponseBase<DomainSearchDto>();
            try
            {
                var entity = new DomainSearch
                {
                    Domain = input.Domain,
                    Team = input.Team,
                    Pic = input.Pic,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                await _domainSearchRepository.InsertAsync(entity);

                response.Data = new DomainSearchDto
                {
                    Id = entity.Id,
                    Domain = entity.Domain,
                    Team = entity.Team,
                    Pic = entity.Pic,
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


        public async Task<ApiResponseBase<bool>> CreateListAsync(List<CreateUpdateDomainSearchDto> inputs)
        {
            var response = new ApiResponseBase<bool>();
            try
            {
                var listUpdate = new List<DomainSearch>();
                var listAdd = new List<DomainSearch>();

                //if item.Domain in of inputs exits then update else add
                foreach (var item in inputs)
                {
                    var entity = await _domainSearchRepository.FirstOrDefaultAsync(x => x.Domain == item.Domain);
                    if (entity != null)
                    {
                        entity.Team = item.Team;
                        entity.Pic = item.Pic;
                        entity.UpdatedAt = DateTime.UtcNow;
                        listUpdate.Add(entity);
                    }
                    else
                    {
                        listAdd.Add(new DomainSearch
                        {
                            Domain = item.Domain,   
                            Team = item.Team,
                            Pic = item.Pic,
                            CreatedAt = DateTime.UtcNow,
                            UpdatedAt = DateTime.UtcNow
                        });
                    }
                }

                _domainSearchRepository.UpdateRange(listUpdate);
                await _domainSearchRepository.AddRangeAsync(listAdd);

                response.Data = true;
                return response;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                return response;
            }
        }

        public async Task<ApiResponseBase<bool>> UpdateAsync(int id, CreateUpdateDomainSearchDto input)
        {
            var response = new ApiResponseBase<bool>();
            try
            {
                var entity = await _domainSearchRepository.FirstOrDefaultAsync(x => x.Id == id);
                if (entity == null)
                {
                    response.Message = "DomainSearch not found";
                    return response;
                }

                entity.Domain = input.Domain;
                entity.Team = input.Team;
                entity.Pic = input.Pic;
                entity.UpdatedAt = DateTime.UtcNow;

                await _domainSearchRepository.UpdateAsync(entity);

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
                var entity = await _domainSearchRepository.FirstOrDefaultAsync(x => x.Id == id);
                if (entity == null)
                {
                    response.Message = "DomainSearch not found";
                    return response;
                }

                _domainSearchRepository.Remove(entity);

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

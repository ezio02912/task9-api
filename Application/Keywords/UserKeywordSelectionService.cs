using Contract.Base;
using Contract.Keywords;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.Keywords;
using Volo.Abp.DependencyInjection;

namespace Application.Keywords
{
    public class UserKeywordSelectionService : ServiceBase, IUserKeywordSelectionService, ITransientDependency
    {
        private readonly UserKeywordSelectionRepository _uksRepository;

        public UserKeywordSelectionService(UserKeywordSelectionRepository uksRepository)
        {
            _uksRepository = uksRepository;
        }

        public async Task<ResponseHttpBaseList<UserKeywordSelectionDto>> GetListByUserAsync(int userId, bool? isActive)
        {
            var res = new ResponseHttpBaseList<UserKeywordSelectionDto>();
            try
            {
                var query = _uksRepository.GetQueryable().Where(x => x.UserId == userId);
                if (isActive.HasValue)
                    query = query.Where(x => x.IsActive == isActive);
                var items = await query
                    .OrderByDescending(x => x.SelectedAt)
                    .Select(x => new UserKeywordSelectionDto
                    {
                        Id = x.Id,
                        UserId = x.UserId,
                        KeywordId = x.KeywordId,
                        IsActive = x.IsActive,
                        SelectedAt = x.SelectedAt,
                        DeselectedAt = x.DeselectedAt,
                        Note = x.Note
                    })
                    .ToListAsync();
                res.Data = items;
                res.Total = items.Count;
                return res;
            }
            catch (Exception ex)
            {
                res.Status = false;
                res.Message = ex.Message;
                return res;
            }
        }

        public async Task<ResponseHttpBaseList<UserKeywordSelectionDto>> GetListByKeywordAsync(long keywordId)
        {
            var res = new ResponseHttpBaseList<UserKeywordSelectionDto>();
            try
            {
                var query = _uksRepository.GetQueryable().Where(x => x.KeywordId == keywordId);
                var items = await query
                    .OrderByDescending(x => x.SelectedAt)
                    .Select(x => new UserKeywordSelectionDto
                    {
                        Id = x.Id,
                        UserId = x.UserId,
                        KeywordId = x.KeywordId,
                        IsActive = x.IsActive,
                        SelectedAt = x.SelectedAt,
                        DeselectedAt = x.DeselectedAt,
                        Note = x.Note
                    })
                    .ToListAsync();
                res.Data = items;
                res.Total = items.Count;
                return res;
            }
            catch (Exception ex)
            {
                res.Status = false;
                res.Message = ex.Message;
                return res;
            }
        }

        public async Task<ResponseHttpBase<bool>> CreateAsync(CreateUpdateUserKeywordSelectionDto input)
        {
            var res = new ResponseHttpBase<bool>();
            try
            {
                // UNIQUE(UserId, KeywordId)
                var existed = await _uksRepository.FirstOrDefaultAsync(x => x.UserId == input.UserId && x.KeywordId == input.KeywordId);
                if (existed !=null && existed.IsActive)
                {
                    res.Message = "User already selected this keyword and is active";
                    return res;
                }else if (existed !=null  && !existed.IsActive && input.IsActive){
                    existed.IsActive = true;
                    existed.DeselectedAt = null;
                    existed.Note = input.Note;
                    await _uksRepository.UpdateAsync(existed);
                    res.Data = true;
                    res.Message = string.Empty;
                    return res;
                }else {

                    var entity = new Domain.Keywords.UserKeywordSelection
                    {
                        UserId = input.UserId,
                        KeywordId = input.KeywordId,
                        IsActive = input.IsActive,
                        SelectedAt = DateTime.UtcNow,
                        DeselectedAt = input.DeselectedAt,
                        Note = input.Note
                    };
                    await _uksRepository.AddAsync(entity);
                    res.Data = true;
                    res.Message = string.Empty;
                    return res;
                }
            }
            catch (Exception ex)
            {
                res.Status = false;
                res.Message = ex.Message;
                return res;
            }
        }

        public async Task<ResponseHttpBase<bool>> DeactivateAsync(long id)
        {
            var res = new ResponseHttpBase<bool>();
            try
            {
                var entity = await _uksRepository.FirstOrDefaultAsync(x => x.Id == id);
                if (entity == null)
                {
                    res.Status = false;
                    res.Message = "Not found";
                    return res;
                }
                entity.IsActive = false;
                entity.DeselectedAt = DateTime.UtcNow;
                await _uksRepository.UpdateAsync(entity);
                res.Data = true;
                return res;
            }
            catch (Exception ex)
            {
                res.Status = false;
                res.Message = ex.Message;
                return res;
            }
        }

        public async Task<ResponseHttpBase<UserKeywordSelectionDto>> GetByUserAndKeywordAsync(int userId, long keywordId)
        {
            var res = new ResponseHttpBase<UserKeywordSelectionDto>();
            try
            {
                var entity = await _uksRepository.FirstOrDefaultAsync(x => x.UserId == userId && x.KeywordId == keywordId);
                if (entity == null)
                {
                    res.Status = false;
                    res.Message = "Not found";
                    return res;
                }
                res.Data = new UserKeywordSelectionDto
                {
                    Id = entity.Id,
                    UserId = entity.UserId,
                    KeywordId = entity.KeywordId,
                    IsActive = entity.IsActive,
                    SelectedAt = entity.SelectedAt,
                    DeselectedAt = entity.DeselectedAt,
                    Note = entity.Note
                };
                return res;
            }
            catch (Exception ex)
            {
                res.Status = false;
                res.Message = ex.Message;
                return res;
            }   
        }
    }
}



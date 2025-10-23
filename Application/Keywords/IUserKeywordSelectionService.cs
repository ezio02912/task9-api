using Contract.Base;
using Contract.Keywords;

namespace Application.Keywords
{
    public interface IUserKeywordSelectionService
    {
        Task<ResponseHttpBaseList<UserKeywordSelectionDto>> GetListByUserAsync(int userId, bool? isActive);
        Task<ResponseHttpBaseList<UserKeywordSelectionDto>> GetListByKeywordAsync(long keywordId);
        Task<ResponseHttpBase<bool>> CreateAsync(CreateUpdateUserKeywordSelectionDto input);
        Task<ResponseHttpBase<bool>> DeactivateAsync(long id);
        Task<ResponseHttpBase<UserKeywordSelectionDto>> GetByUserAndKeywordAsync(int userId, long keywordId);
    }
}



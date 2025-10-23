using Contract;
using Contract.Base;
using Contract.TelegramBot;

namespace Application.TelegramContentGroups
{
    public interface ITelegramContentGroupService
    {
        Task<ResponseHttpBaseList<TelegramContentGroupDto>> GetListAsync(BaseFilterPagingDto? filter);
        Task<ResponseHttpBase<TelegramContentGroupDto>> GetByIdAsync(int id);
        Task<ResponseHttpBase<TelegramContentGroupDto>> CreateAsync(TelegramContentGroupDto dto);
    }
}
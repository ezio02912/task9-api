using AutoMapper;
using Contract.Base;
using Contract;
using Contract.TelegramBot;
using Domain.TelegramBots;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.TelegramContentGroups;
using Volo.Abp.DependencyInjection;

namespace Application.TelegramContentGroups
{
    public class TelegramContentGroupService : ServiceBase, ITelegramContentGroupService,ITransientDependency
    {
        private readonly TelegramContentGroupRepository _telegramContentGroupRepository;
        private readonly IMapper _mapper;
        public TelegramContentGroupService(TelegramContentGroupRepository telegramContentGroupRepository, IMapper mapper) => 
        (_telegramContentGroupRepository, _mapper) = (telegramContentGroupRepository, mapper);
        
        public async Task<ResponseHttpBaseList<TelegramContentGroupDto>> GetListAsync(BaseFilterPagingDto? filter)
        {
            var response = new ResponseHttpBaseList<TelegramContentGroupDto>();
            try
            {
                var query = _telegramContentGroupRepository.GetQueryable().Where(x => 
                string.IsNullOrEmpty(filter.FilterText) ? true : (x.ChatTitle!.Contains(filter.FilterText) || x.Caption!.Contains(filter.FilterText) || x.Message!.Contains(filter.FilterText)));
                response.Total = await query.CountAsync();
                query = query.OrderByDescending(x => x.CreatedAt);
                
                response.Data = await query.Select(x => new TelegramContentGroupDto
                {
                    Id = x.Id,
                    ChatId = x.ChatId,
                    ChatTitle = x.ChatTitle,
                    Caption = x.Caption,
                    PhotoUrl = x.PhotoUrl,
                    Message = x.Message,
                    Status = x.Status,
                    CreatedAt = x.CreatedAt
                }).Skip(filter.Skip).Take(filter.Take).ToListAsync();
                return response;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                return response;
            }
        }

        public async Task<ResponseHttpBase<TelegramContentGroupDto>> GetByIdAsync(int id)
        {
            var response = new ResponseHttpBase<TelegramContentGroupDto>();
            var data = await _telegramContentGroupRepository.GetAsync(x=>x.Id == id);
            if (data == null)
            {
                return new ResponseHttpBase<TelegramContentGroupDto> { Message = "Không tìm thấy dữ liệu" };
            }
            var dto = _mapper.Map<TelegramContentGroupDto>(data);
            return new ResponseHttpBase<TelegramContentGroupDto> { Data = dto };
        }

        public async Task<ResponseHttpBase<TelegramContentGroupDto>> CreateAsync(TelegramContentGroupDto dto)
        {
            var response = new ResponseHttpBase<TelegramContentGroupDto>();
            try{
                var data = _mapper.Map<TelegramContentGroup>(dto);
                await _telegramContentGroupRepository.AddAsync(data);
                return new ResponseHttpBase<TelegramContentGroupDto> { Data = _mapper.Map<TelegramContentGroupDto>(data) };
            }
            catch (Exception ex)
            {
                return new ResponseHttpBase<TelegramContentGroupDto> { Message = ex.Message };
            }
        }

    }
}
using Application.TelegramContentGroups;
using Contract;
using Contract.TelegramBot;
using Microsoft.AspNetCore.Mvc;
using WebApi.Services;

namespace WebApi.Controllers;

[ApiController]
[Route("api/telegram-content-group/")]
public class TelegramContentGroupController : ControllerBase
{
    private readonly ILogger<TelegramBotController> _logger;
    private readonly ITelegramContentGroupService _telegramContentGroupService;
    private readonly MinioService _minioService;
    public TelegramContentGroupController(
        ILogger<TelegramBotController> logger,
        ITelegramContentGroupService telegramContentGroupService,
        MinioService minioService)
    {
        _logger = logger;
        _telegramContentGroupService = telegramContentGroupService;
        _minioService = minioService;
    }

    [HttpPost]
    [Route("get-list")]
    public async Task<ApiResponseBase<List<TelegramContentGroupDto>>> GetList(BaseFilterPagingDto? filter)
    {
        var response = new ApiResponseBase<List<TelegramContentGroupDto>>();
        var result = await _telegramContentGroupService.GetListAsync(filter);
        response.Data = result.Data;
        response.TotalItems = result.Total;
        foreach (var item in response.Data)
        {
            var res = await _minioService.GetFileUrlAsync(item.PhotoUrl);
            item.PhotoUrl = res.IsSuccess ? res.Data : "";
        }
        return response;
    }
} 
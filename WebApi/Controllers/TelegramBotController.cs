using Application.TelegramContentGroups;
using Contract;
using Contract.TelegramBot;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApi.Authorization;

namespace WebApi.Controllers;

[ApiController]
[Route("api/telegram-bot/")]
[AllowAnonymous]

public class TelegramBotController : ControllerBase
{
    private readonly ILogger<TelegramBotController> _logger;
    private readonly ITelegramContentGroupService _telegramContentGroupService;
    public TelegramBotController(
        ILogger<TelegramBotController> logger,
        ITelegramContentGroupService telegramContentGroupService)
    {
        _logger = logger;
        _telegramContentGroupService = telegramContentGroupService;
    }
    
    [HttpPost]
    public async Task<ApiResponseBase<TelegramContentGroupDto>> Post([FromBody] TelegramContentGroupDto contentGroup)
    {
        var response = new ApiResponseBase<TelegramContentGroupDto>();
        try
        {
            if(contentGroup.Message.IndexOf("&nbsp;") != -1)
            {
                contentGroup.Message = contentGroup.Message.Replace("&nbsp;", " ");
            }

            var result = await _telegramContentGroupService.CreateAsync(contentGroup);
            response.Data = result.Data;
        }
        catch (Exception ex)
        {   
            response.Message = ex.Message;
        }

        return response;
    }
} 
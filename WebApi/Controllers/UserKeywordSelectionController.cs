using Application.Keywords;
using Contract.Base;
using Contract.Keywords;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/user-keyword-selection/")]
    public class UserKeywordSelectionController : ControllerBase
    {
        private readonly IUserKeywordSelectionService _service;

        public UserKeywordSelectionController(IUserKeywordSelectionService service)
        {
            _service = service;
        }

        [HttpGet]
        [Route("get-list-by-user/{userId}")]
        public async Task<ResponseHttpBaseList<UserKeywordSelectionDto>> GetListByUser(int userId, [FromQuery] bool? isActive)
        {
            return await _service.GetListByUserAsync(userId, isActive);
        }

        [HttpGet]
        [Route("get-list-by-keyword/{keywordId}")]
        public async Task<ResponseHttpBaseList<UserKeywordSelectionDto>> GetListByKeyword(long keywordId)
        {
            return await _service.GetListByKeywordAsync(keywordId);
        }

        [HttpPost]
        [Route("create")]
        public async Task<ResponseHttpBase<bool>> Create([FromBody] CreateUpdateUserKeywordSelectionDto input)
        {
            return await _service.CreateAsync(input);
        }

        [HttpPost]
        [Route("deactivate/{id}")]
        public async Task<ResponseHttpBase<bool>> Deactivate(long id)
        {
            return await _service.DeactivateAsync(id);
        }

        [HttpGet]
        [Route("get-by-user-and-keyword/{userId}/{keywordId}")]
        public async Task<ResponseHttpBase<UserKeywordSelectionDto>> GetByUserAndKeyword(int userId, long keywordId)
        {
            return await _service.GetByUserAndKeywordAsync(userId, keywordId);
        }
    }
}



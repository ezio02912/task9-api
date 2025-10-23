using Application.AIChats;
using Contract;
using Contract.AIChats;
using Contract.Base;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/ai-chat/")]
    [Authorize]
    public class AIChatController : ControllerBase
    {
        private readonly AIChatService _aiChatService;

        public AIChatController(AIChatService aiChatService)
        {
            _aiChatService = aiChatService;
        }

        /// <summary>
        /// Chat with AI agent and save history
        /// </summary>
        /// <param name="input">Chat input</param>
        /// <returns>AI response</returns>
        [HttpPost]
        [Route("chat")]
        public async Task<ApiResponseBase<AIChatResponseDto>> ChatWithAI(CreateAIChatDto input)
        {
            return await _aiChatService.ChatWithAIAsync(input);
        }

        /// <summary>
        /// Get chat history for current user
        /// </summary>
        /// <param name="userId">User ID</param>
        /// <param name="limit">Number of records to retrieve</param>
        /// <returns>Chat history</returns>
        [HttpGet]
        [Route("history/{userId}")]
        public async Task<ApiResponseBase<List<AIChatDto>>> GetChatHistory(int userId, [FromQuery] int limit = 50)
        {
            return await _aiChatService.GetChatHistoryAsync(userId, limit);
        }

        /// <summary>
        /// Get all chats with filtering and pagination
        /// </summary>
        /// <param name="filter">Filter criteria</param>
        /// <returns>Paginated chat list</returns>
        [HttpPost]
        [Route("get-list")]
        public async Task<ApiResponseBase<List<AIChatDto>>> GetChatList(AIChatFilterDto filter)
        {
            return await _aiChatService.GetChatListAsync(filter);
        }

        /// <summary>
        /// Get specific chat by ID
        /// </summary>
        /// <param name="id">Chat ID</param>
        /// <returns>Chat details</returns>
        [HttpGet]
        [Route("get-by-id/{id}")]
        public async Task<ApiResponseBase<AIChatDto?>> GetChatById(int id)
        {
            return await _aiChatService.GetChatByIdAsync(id);
        }

        /// <summary>
        /// Delete a chat record
        /// </summary>
        /// <param name="id">Chat ID</param>
        /// <returns>Success status</returns>
        [HttpDelete]
        [Route("delete/{id}")]
        public async Task<ApiResponseBase<bool>> DeleteChat(int id)
        {
            return await _aiChatService.DeleteChatAsync(id);
        }

        /// <summary>
        /// Search chats by content
        /// </summary>
        /// <param name="searchText">Search text</param>
        /// <param name="userId">Optional user filter</param>
        /// <returns>Matching chats</returns>
        [HttpGet]
        [Route("search")]
        public async Task<ApiResponseBase<List<AIChatDto>>> SearchChats([FromQuery] string searchText, [FromQuery] int? userId = null)
        {
            return await _aiChatService.SearchChatsAsync(searchText, userId);
        }
    }
}

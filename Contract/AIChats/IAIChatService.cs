using Contract.Base;

namespace Contract.AIChats
{
    /// <summary>
    /// Interface for AI Chat Service
    /// </summary>
    public interface IAIChatService
    {
        /// <summary>
        /// Send question to AI agent and save chat history
        /// </summary>
        /// <param name="input">Create AI Chat DTO</param>
        /// <returns>AI Chat Response with answer</returns>
        Task<ApiResponseBase<AIChatResponseDto>> ChatWithAIAsync(CreateAIChatDto input);
        
        /// <summary>
        /// Get chat history for a specific user
        /// </summary>
        /// <param name="userId">User ID</param>
        /// <param name="limit">Number of recent chats to retrieve</param>
        /// <returns>List of chat history</returns>
        Task<ApiResponseBase<List<AIChatDto>>> GetChatHistoryAsync(int userId, int limit = 50);
        
        /// <summary>
        /// Get all chat records with filtering and pagination
        /// </summary>
        /// <param name="filter">Filter criteria</param>
        /// <returns>Paginated list of chat records</returns>
        Task<ApiResponseBase<List<AIChatDto>>> GetChatListAsync(AIChatFilterDto filter);
        
        /// <summary>
        /// Get a specific chat by ID
        /// </summary>
        /// <param name="id">Chat ID</param>
        /// <returns>Chat details</returns>
        Task<ApiResponseBase<AIChatDto?>> GetChatByIdAsync(int id);
        
        /// <summary>
        /// Delete a chat record
        /// </summary>
        /// <param name="id">Chat ID</param>
        /// <returns>Success status</returns>
        Task<ApiResponseBase<bool>> DeleteChatAsync(int id);
        
        /// <summary>
        /// Search chats by content
        /// </summary>
        /// <param name="searchText">Search text</param>
        /// <param name="userId">Optional user filter</param>
        /// <returns>List of matching chats</returns>
        Task<ApiResponseBase<List<AIChatDto>>> SearchChatsAsync(string searchText, int? userId = null);
    }
}

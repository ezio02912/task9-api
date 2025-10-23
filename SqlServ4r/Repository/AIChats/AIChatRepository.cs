using Domain.AIChat;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.AIChats
{
    public class AIChatRepository : GenericRepository<AIChat, int>, ITransientDependency
    {
        public AIChatRepository(DreamContext context) : base(context)
        {
        }

        // Additional repository methods specific to AIChat can be added here
        // For example: GetChatHistoryByUserId, GetRecentChats, etc.
        
        /// <summary>
        /// Get chat history for a specific user
        /// </summary>
        /// <param name="userId">User ID</param>
        /// <param name="limit">Number of records to retrieve</param>
        /// <returns>List of AI chat records</returns>
        public async Task<List<AIChat>> GetChatHistoryByUserIdAsync(int userId, int limit = 50)
        {
            var query = GetQueryable()
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.CreatedAt)
                .Take(limit);
            
            return await query.ToListAsync();
        }
        
        /// <summary>
        /// Get recent chats across all users
        /// </summary>
        /// <param name="limit">Number of records to retrieve</param>
        /// <returns>List of recent AI chat records</returns>
        public async Task<List<AIChat>> GetRecentChatsAsync(int limit = 100)
        {
            var query = GetQueryable()
                .OrderByDescending(x => x.CreatedAt)
                .Take(limit);
            
            return await query.ToListAsync();
        }
        
        /// <summary>
        /// Search chats by question or answer content
        /// </summary>
        /// <param name="searchText">Text to search</param>
        /// <param name="userId">Optional user ID filter</param>
        /// <returns>List of matching AI chat records</returns>
        public async Task<List<AIChat>> SearchChatsAsync(string searchText, int? userId = null)
        {
            return await GetListAsync(x => 
                (userId == null || x.UserId == userId.Value) &&
                (x.Question.Contains(searchText) || x.Answer.Contains(searchText)));
        }
    }
}

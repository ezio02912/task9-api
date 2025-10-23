using Contract.Base;

namespace Contract.AIChats
{
    /// <summary>
    /// Filter and pagination DTO for AI Chat search
    /// </summary>
    public class AIChatFilterDto : FilterPagingBase
    {
        /// <summary>
        /// Filter by specific user ID
        /// </summary>
        public int? UserId { get; set; }
        
        /// <summary>
        /// Search text in question or answer
        /// </summary>
        public string? SearchText { get; set; }
        
        /// <summary>
        /// Filter by date from
        /// </summary>
        public DateTime? FromDate { get; set; }
        
        /// <summary>
        /// Filter by date to
        /// </summary>
        public DateTime? ToDate { get; set; }
    }
}

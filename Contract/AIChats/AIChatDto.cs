using Contract.Base;

namespace Contract.AIChats
{
    /// <summary>
    /// DTO for AIChat entity
    /// </summary>
    public class AIChatDto : BaseDto
    {
        /// <summary>
        /// User ID who asked the question
        /// </summary>
        public int UserId { get; set; }
        
        /// <summary>
        /// User's question to AI
        /// </summary>
        public string Question { get; set; } = string.Empty;
        
        /// <summary>
        /// AI's response/answer
        /// </summary>
        public string Answer { get; set; } = string.Empty;
        
        /// <summary>
        /// Timestamp when the chat was created
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }
}

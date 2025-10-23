using System.ComponentModel.DataAnnotations;

namespace Contract.AIChats
{
    /// <summary>
    /// DTO for creating new AI chat
    /// </summary>
    public class CreateAIChatDto
    {
        /// <summary>
        /// User ID who is asking the question
        /// </summary>
        [Required]
        public int UserId { get; set; }
        
        /// <summary>
        /// User's question to AI agent
        /// </summary>
        [Required]
        public string Question { get; set; } = string.Empty;
        [Required]
        public string Answer { get; set; } = string.Empty;
    }
}

namespace Contract.AIChats
{
    /// <summary>
    /// Response DTO for AI Chat API call
    /// </summary>
    public class AIChatResponseDto
    {
        /// <summary>
        /// Chat ID that was created
        /// </summary>
        public int ChatId { get; set; }
        
        /// <summary>
        /// User's original question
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
        
        /// <summary>
        /// Status of the API call
        /// </summary>
        public bool Success { get; set; }
        
        /// <summary>
        /// Error message if any
        /// </summary>
        public string? ErrorMessage { get; set; }
    }
}

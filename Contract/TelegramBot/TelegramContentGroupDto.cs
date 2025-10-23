using Core.Enum;

namespace Contract.TelegramBot
{
    public class TelegramContentGroupDto
    {
        public int Id { get; set; }
        public string? ChatId { get; set; }
        public string? ChatTitle { get; set; }
        public string? Caption { get; set; }
        public string? PhotoUrl { get; set; }
        public string? Message { get; set; }
        public TelegramPostContentStatus Status { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
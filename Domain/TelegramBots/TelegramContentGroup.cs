using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Enum;

namespace Domain.TelegramBots 
{
    [Table("telegram_content_groups")]
	public class TelegramContentGroup
	{
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }
        [Column("chat_id")]
        public string? ChatId { get; set; }
        [Column("chat_title")]
        public string? ChatTitle { get; set; }
        [Column("caption")]
        public string? Caption { get; set; }
        [Column("photo_url")]
        public string? PhotoUrl { get; set; }
        [Column("message")]
        public string? Message { get; set; }
        public TelegramPostContentStatus Status 
        { 
            get 
            { 
                if (string.IsNullOrEmpty(Message))
                {
                    return TelegramPostContentStatus.Bad;
                }

                return Message switch
                {
                    var msg when msg.ToLower().Contains("needimprove") || msg.ToLower().Contains("bad") => TelegramPostContentStatus.Bad,
                    var msg when msg.ToLower().Contains("good") 
                    => TelegramPostContentStatus.Good,
                    _ => TelegramPostContentStatus.Bad
                };
            }
        }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}


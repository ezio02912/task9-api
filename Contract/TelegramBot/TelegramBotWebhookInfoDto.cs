

namespace Contract.TelegramBot
{
    public class TelegramBotWebhookInfoDto
    {
        public string? Url { get; set; }
        public bool HasCustomCertificate { get; set; }
        public int PendingUpdateCount { get; set; }
        public DateTime? LastErrorDate { get; set; }
        public string? LastErrorMessage { get; set; }
        public int? MaxConnections { get; set; }
    }
}
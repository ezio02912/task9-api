using Contract.Base;

namespace Contract.DomainCheckDailys
{
    /// <summary>
    /// Filter DTO for searching DomainCheckDaily entities with pagination
    /// </summary>
    public class DomainCheckDailyFilterDto : FilterPagingBase
    {
        public string? Domain { get; set; }
        public string? Type { get; set; }
        public string? Text { get; set; }
        public bool? IsMainsite { get; set; }
        public bool? IsBold { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}

using Contract.Base;

namespace Contract.DomainSearchs
{
    /// <summary>
    /// Filter DTO for searching DomainSearch entities with pagination
    /// </summary>
    public class DomainSearchFilterDto : FilterPagingBase
    {
        public string? Domain { get; set; }
        public string? Team { get; set; }
        public string? Pic { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}

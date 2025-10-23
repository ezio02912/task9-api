using System;

namespace Contract.DomainCheckDailys
{
    /// <summary>
    /// Data Transfer Object for DomainCheckDaily entity
    /// </summary>
    public class DomainCheckDailyDto
    {
        public int Id { get; set; }
        public string Domain { get; set; }
        public string Type { get; set; }
        public string BackgroundColor { get; set; }
        public string TextColor { get; set; }
        public bool IsMainsite { get; set; }
        public bool IsBold { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}

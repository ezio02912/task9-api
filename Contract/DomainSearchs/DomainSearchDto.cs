using System;

namespace Contract.DomainSearchs
{
    /// <summary>
    /// Data Transfer Object for DomainSearch entity
    /// </summary>
    public class DomainSearchDto
    {
        public int Id { get; set; }
        public string Domain { get; set; }
        public string Team { get; set; }
        public string Pic { get; set; }
        public string? BackgroundColorTeam { get; set; }
        public string? TextColorTeam { get; set; }
        public string? BackgroundColorPic { get; set; }
        public string? TextColorPic { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}

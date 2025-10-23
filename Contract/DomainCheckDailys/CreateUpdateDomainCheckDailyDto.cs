using System.ComponentModel.DataAnnotations;

namespace Contract.DomainCheckDailys
{
    /// <summary>
    /// DTO for creating or updating DomainCheckDaily entity
    /// </summary>
    public class CreateUpdateDomainCheckDailyDto
    {
        [Required(ErrorMessage = "Domain is required")]
        [StringLength(255, ErrorMessage = "Domain cannot exceed 255 characters")]
        public string Domain { get; set; }

        [Required(ErrorMessage = "Type is required")]
        [StringLength(255, ErrorMessage = "Type cannot exceed 255 characters")]
        public string Type { get; set; }

        [StringLength(255, ErrorMessage = "Background color cannot exceed 255 characters")]
        public string BackgroundColor { get; set; } = string.Empty;

        [StringLength(255, ErrorMessage = "Text color cannot exceed 255 characters")]
        public string TextColor { get; set; } = string.Empty;

        public bool IsMainsite { get; set; } = false;
        public bool IsBold { get; set; } = false;
    }
}

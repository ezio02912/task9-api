using System.ComponentModel.DataAnnotations;

namespace Contract.DomainSearchs
{
    /// <summary>
    /// DTO for creating or updating DomainSearch entity
    /// </summary>
    public class CreateUpdateDomainSearchDto
    {
        [Required(ErrorMessage = "Domain is required")]
        [StringLength(255, ErrorMessage = "Domain cannot exceed 255 characters")]
        public string Domain { get; set; }

        [Required(ErrorMessage = "Team is required")]
        [StringLength(255, ErrorMessage = "Team cannot exceed 255 characters")]
        public string Team { get; set; }

        [Required(ErrorMessage = "Pic is required")]
        [StringLength(255, ErrorMessage = "Pic cannot exceed 255 characters")]
        public string Pic { get; set; }
    }
}

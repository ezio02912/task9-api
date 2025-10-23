using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.DomainCheckDailys
{
    /// <summary>
    /// Entity for domain check daily information
    /// </summary>
    [Table("domain_check_dailys")]
    public class DomainCheckDaily 
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }
        
        [Column("domain")]
        public string Domain { get; set; } = string.Empty;
        
        [Column("type")]
        public string Type { get; set; } = string.Empty;
        
        [Column("background_color")]
        public string BackgroundColor { get; set; } = string.Empty;
        
        [Column("text_color")]
        public string TextColor { get; set; } = string.Empty;
        
        [Column("is_mainsite")]
        public bool IsMainsite { get; set; } = false;
        
        [Column("is_bold")]
        public bool IsBold { get; set; } = false;
        
        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
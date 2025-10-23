using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.DomainSearchs
{
    [Table("domain_searches")]
    public class DomainSearch 
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }
        [Column("domain")]
        public string Domain { get; set; }
        [Column("team")]
        public string Team { get; set; }
        [Column("pic")]
        public string Pic { get; set; }
        [Column("background_color_team")]
        public string? BackgroundColorTeam { get; set; }
        [Column("text_color_team")]
        public string? TextColorTeam { get; set; }
        [Column("background_color_pic")]
        public string? BackgroundColorPic { get; set; }
        [Column("text_color_pic")]
        public string? TextColorPic { get; set; }
        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
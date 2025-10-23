using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.CpdDailies
{
    /// <summary>
    /// CPD Daily snapshot entity - stores daily QC upload snapshots
    /// </summary>
    [Table("cpd_daily")]
    public class CpdDaily
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [Required]
        [Column("date_key")]
        public DateOnly DateKey { get; set; }

        [Column("pic")]
        [MaxLength(100)]
        public string? Pic { get; set; }

        [Column("publink")]
        public string? Publink { get; set; }

        [Column("brand")]
        [MaxLength(255)]
        public string? Brand { get; set; }

        [Column("position")]
        [MaxLength(255)]
        public string? Position { get; set; }

        [Column("original_link")]
        public string? OriginalLink { get; set; }

        [Column("short_link")]
        public string? ShortLink { get; set; }

        [Column("folder_banner")]
        [MaxLength(255)]
        public string? FolderBanner { get; set; }

        [Column("file_name_banner")]
        [MaxLength(255)]
        public string? FileNameBanner { get; set; }

        [Column("xpath_live")]
        public string? XpathLive { get; set; }

        [Column("dimension")]
        [MaxLength(50)]
        public string? Dimension { get; set; }

        [Column("shortlink_check")]
        public string? ShortlinkCheck { get; set; }

        [Column("status")]
        [MaxLength(50)]
        public string? Status { get; set; }

        [Column("alt_status")]
        [MaxLength(50)]
        public string? AltStatus { get; set; }

        [Column("title_status")]
        [MaxLength(50)]
        public string? TitleStatus { get; set; }

        [Column("banner_check_note")]
        public string? BannerCheckNote { get; set; }

        [Required]
        [Column("business_key_hash")]
        [MaxLength(64)]
        public string BusinessKeyHash { get; set; } = string.Empty;

        [Required]
        [Column("content_hash")]
        [MaxLength(64)]
        public string ContentHash { get; set; } = string.Empty;

        [Required]
        [Column("import_batch_id")]
        public Guid ImportBatchId { get; set; } = Guid.NewGuid();

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

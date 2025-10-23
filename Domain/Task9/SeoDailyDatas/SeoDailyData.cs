using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Brands;

namespace Domain.Task9.SeoDailyDatas
{
    /// <summary>
    /// Entity for SEO daily data - stores keyword rankings and search volumes
    /// </summary>
    [Table("seo_daily_datas", Schema = "qcadmin")]
    public class SeoDailyData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("data_date")]
        public DateTime DataDate { get; set; }

        [Required]
        [Column("keyword")]
        [StringLength(255)]
        public string Keyword { get; set; } = string.Empty;

        [Column("search_volume_previous_month")]
        public int? SearchVolumePreviousMonth { get; set; }

        [Column("search_volume_current_month")]
        public int? SearchVolumeCurrentMonth { get; set; }

        [Required]
        [Column("team")]
        [StringLength(50)]
        public string Team { get; set; } = string.Empty;

        [Column("brand_id")]
        public int? BrandId { get; set; }

        [ForeignKey(nameof(BrandId))]
        public virtual Brand? Brand { get; set; }

        [Column("top_1")]
        [StringLength(255)]
        public string? Top1 { get; set; }

        [Column("top_2")]
        [StringLength(255)]
        public string? Top2 { get; set; }

        [Column("top_3")]
        [StringLength(255)]
        public string? Top3 { get; set; }

        [Column("top_4")]
        [StringLength(255)]
        public string? Top4 { get; set; }

        [Column("top_5")]
        [StringLength(255)]
        public string? Top5 { get; set; }

        [Column("top_6")]
        [StringLength(255)]
        public string? Top6 { get; set; }

        [Column("top_7")]
        [StringLength(255)]
        public string? Top7 { get; set; }

        [Column("top_8")]
        [StringLength(255)]
        public string? Top8 { get; set; }

        [Column("top_9")]
        [StringLength(255)]
        public string? Top9 { get; set; }

        [Column("top_10")]
        [StringLength(255)]
        public string? Top10 { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}

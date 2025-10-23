using System.ComponentModel.DataAnnotations;
using Core.Enum;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.SeoKpiWeights
{
    public class SeoKpiWeight
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }
        [Column("level")]
        public EmployeeLevel Level { get; set; } = default!;    // Junior, Middle, Senior, SLead/Lead
        [Column("ranking")]
        public TopRange Ranking { get; set; } = default!; // Top1, Top2_3, Top4_5, Top6_7, Top8_10
        [Column("search_volume_very_easy_range")]
        public decimal SearchVolumeVeryEasyRange { get; set; } // Rất dễ <100k
        [Column("search_volume_easy_range")]
        public decimal SearchVolumeEasyRange { get; set; }     // Dễ 100k-500k
        [Column("search_volume_medium_range")]
        public decimal SearchVolumeMediumRange { get; set; }   // Trung bình 500k-1M
        [Column("search_volume_hard_level1_range")]
        public decimal SearchVolumeHardLevel1Range { get; set; } // Khó 1M-2M
        [Column("search_volume_hard_level2_range")]
        public decimal SearchVolumeHardLevel2Range { get; set; } // Khó cao 2M-3M
        [Column("search_volume_hard_level3_range")]
        public decimal SearchVolumeHardLevel3Range { get; set; } // Rất khó 3M-5M
        [Column("search_volume_hard_level4_range")]
        public decimal SearchVolumeHardLevel4Range { get; set; } // Cực khó 5M-10M
        [Column("search_volume_hard_level5_range")]
        public decimal SearchVolumeHardLevel5Range { get; set; } // Siêu khó >10M
    }
}
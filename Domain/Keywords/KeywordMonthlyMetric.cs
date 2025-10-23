using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Keywords
{
    [Table("keyword_monthly_metrics")]
    public class KeywordMonthlyMetric
    {
        [Key]
        [Column("keyword_id", Order = 0)]
        public long KeywordId { get; set; }

        [Key]
        [StringLength(7)]
        [Column("year_month", Order = 1)]
        public string YearMonth { get; set; } = string.Empty; // e.g. "2025-07"

        [Column("search_vol")]
        public int SearchVol { get; set; }
    }
}



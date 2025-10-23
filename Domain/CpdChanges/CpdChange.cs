using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.CpdChanges
{
    /// <summary>
    /// CPD Changes entity - logs changes between two consecutive uploads
    /// </summary>
    [Table("cpd_changes")]
    public class CpdChange
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [Required]
        [Column("date_key")]
        public DateOnly DateKey { get; set; }

        [Required]
        [Column("previous_date")]
        public DateOnly PreviousDate { get; set; }

        [Required]
        [Column("business_key_hash")]
        [MaxLength(64)]
        public string BusinessKeyHash { get; set; } = string.Empty;

        [Required]
        [Column("change_type")]
        [MaxLength(20)]
        public string ChangeType { get; set; } = string.Empty; // CHANGED|NEW|REMOVED

        [Column("change_flags")]
        public string? ChangeFlags { get; set; } // ví dụ: "SHORT_LINK,DIMENSION"

        [Column("changed_columns_json")]
        public string? ChangedColumnsJson { get; set; }

        [Column("importance")]
        public int Importance { get; set; } = 1;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

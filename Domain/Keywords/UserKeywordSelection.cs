using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Keywords
{
    [Table("user_keyword_selections")]
    public class UserKeywordSelection
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public long Id { get; set; }

        [Required]
        [Column("user_id")]
        public int UserId { get; set; }

        [Required]
        [Column("keyword_id")]
        public long KeywordId { get; set; }

        [Required]
        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("selected_at")]
        public DateTime SelectedAt { get; set; } = DateTime.UtcNow;

        [Column("deselected_at")]
        public DateTime? DeselectedAt { get; set; }

        [Column("note")]
        [StringLength(500)]
        public string? Note { get; set; }
    }
}



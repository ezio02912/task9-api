using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.KeywordRankings;

[Table("keyword_rankings")]
public class KeywordRanking
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("ranking_date")]
    public DateTime RankingDate { get; set; }
    [Required]
    [Column("domain")]
    [StringLength(255)]
    public string Domain { get; set; } = string.Empty;
    [Required]
    [Column("keyword")]
    [StringLength(255)]
    public string Keyword { get; set; } = string.Empty;
    [Required]
    [Column("rank")]
    public int Rank { get; set; }

    [Column("volume_1")]
    public int Volume1 { get; set; }
    [Column("volume_2")]
    public int Volume2 { get; set; }


    [Column("group")]
    public string Group { get; set; } = string.Empty;
    [Column("brand")]
    public string Brand { get; set; } = string.Empty;
    [Column("pic_name")]
    public string PicName { get; set; } = string.Empty;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
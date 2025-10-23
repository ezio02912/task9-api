using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Groups;

namespace Domain.Mainsites;

[Table("mainsites")]
public class Mainsite
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; set; }
    [Required]
    [Column("domain")]
    public string Domain { get; set; }
    [Column("created_at")]
    public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;
    [Column("created_by")]
    public string? CreatedBy { get; set; }
    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; } = DateTime.UtcNow;
    [Column("updated_by")]
    public string? UpdatedBy { get; set; }
}
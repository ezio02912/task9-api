using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.PicDomainAssignments;

[Table("pic_domain_assignments")]
public class PicDomainAssignment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; set; }
    [Required]
    [Column("domain")]
    [StringLength(255)]
    public string Domain { get; set; } = string.Empty;
    [Required]
    [Column("pic_name")]
    [StringLength(100)]
    public string PicName { get; set; } = string.Empty;
    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    [Column("start_date")]
    public DateTime StartDate { get; set; }
    [Column("end_date")]
    public DateTime? EndDate { get; set; }
}
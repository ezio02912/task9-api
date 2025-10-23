using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Brands;
using Domain.Groups;

namespace Domain.GroupKeywords;

[Table("group_keywords")]
public class GroupKeyword
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("keyword")]
    public string Keyword { get; set; }

    [Column("group_name")]
    public string? GroupName { get; set; }

    [Column("note")]
    public string? Note { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;


    [ForeignKey("GroupId")]
    public Group? Group { get; set; }
    [Column("group_id")]
    public int? GroupId { get; set; }

}
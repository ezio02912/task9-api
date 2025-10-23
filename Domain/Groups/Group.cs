using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Brands;
using Domain.GroupKeywords;

namespace Domain.Groups;

[Table("groups")]
public class Group
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("name")]
    public string Name { get; set; }

    [Column("note")]
    public string? Note { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; } = DateTime.UtcNow;


    [ForeignKey("BrandId")]
    public Brand? Brand { get; set; }
    [Column("brand_id")]
    public int? BrandId { get; set; }

    public ICollection<GroupKeyword> GroupKeywords { get; set; } = new List<GroupKeyword>();
}
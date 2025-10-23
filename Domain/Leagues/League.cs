using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Groups;

namespace Domain.Leagues;

[Table("leagues")]
public class League
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public int Id { get; set; }
    [Column("name")]
    public string? Name { get; set; }
    [Column("country")]
    public string? Country { get; set; }
    [Column("type")]
    public string? Type { get; set; }
    [Column("active")]
    public bool Active { get; set; } = true;
    [Column("league_id")]
    public int LeagueId { get; set; }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.FootballSchedules
{
    [Table("football_cache")]
    public class FootballSchedule
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }
        [Column("home_team")]
        public string? HomeTeam { get; set; }
        [Column("away_team")]
        public string? AwayTeam { get; set; }
        [Column("date")]
        public string? Date { get; set; }
    }
}
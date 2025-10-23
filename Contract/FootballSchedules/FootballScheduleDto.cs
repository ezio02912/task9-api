using System;

namespace Contract.FootballSchedules
{
    public class FootballScheduleDto
    {
        public int Id { get; set; }
        public string? HomeTeam { get; set; }
        public string? AwayTeam { get; set; }
        public string? Date { get; set; }
    }
}
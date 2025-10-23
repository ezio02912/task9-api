using System;
using System.Collections.Generic;
using Contract.Base;

namespace Contract.Leagues
{
    public class LeagueFilter : FilterPagingBase
    {
        public string? Type { get; set; }
        public string? Name { get; set; }
        public string? Country { get; set; }
        public int? LeagueId { get; set; }
    }
}
using System;
using Domain.Leagues;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.Leagues
{
    public class LeagueRepository :  GenericRepository<League, int>, ITransientDependency
    {
        public LeagueRepository([System.Diagnostics.CodeAnalysis.NotNull] DreamContext context) : base(context)
        {
        }
    }
}
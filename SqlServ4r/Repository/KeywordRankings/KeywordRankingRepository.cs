using System;
using Domain.GreetingCards;
using Domain.KeywordRankings;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.KeywordRankings
{
    public class KeywordRankingRepository :  GenericRepository<KeywordRanking, int>, ITransientDependency
    {
        public KeywordRankingRepository([System.Diagnostics.CodeAnalysis.NotNull] DreamContext context) : base(context)
        {
        }
    }
}
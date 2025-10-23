using Domain.Keywords;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.Keywords
{
    public class KeywordMonthlyMetricRepository : GenericRepository<KeywordMonthlyMetric, long>, ITransientDependency
    {
        public KeywordMonthlyMetricRepository([System.Diagnostics.CodeAnalysis.NotNull] DreamContext context) : base(context)
        {
        }
    }
}



using Domain.SeoKpiWeights;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.SeoKpiWeights
{
    public class SeoKpiWeightRepository : GenericRepository<SeoKpiWeight, int>, ITransientDependency
    {
        public SeoKpiWeightRepository([System.Diagnostics.CodeAnalysis.NotNull] DreamContext context) : base(context)
        {
        }
    }
}



using Domain.Facebooks;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository
{
    public class FacebookGroupRepository :  GenericRepository<FacebookGroup, int>, ITransientDependency
    {
        public FacebookGroupRepository([System.Diagnostics.CodeAnalysis.NotNull] DreamContext context) : base(context)
        {
        }
    }
}
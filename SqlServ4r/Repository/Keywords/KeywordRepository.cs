using Domain.Keywords;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.Keywords
{
    public class KeywordRepository : GenericRepository<Keyword, long>, ITransientDependency
    {
        public KeywordRepository([System.Diagnostics.CodeAnalysis.NotNull] DreamContext context) : base(context)
        {
        }
    }
}



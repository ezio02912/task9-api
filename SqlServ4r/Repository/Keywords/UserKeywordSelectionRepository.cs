using Domain.Keywords;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.Keywords
{
    public class UserKeywordSelectionRepository : GenericRepository<UserKeywordSelection, long>, ITransientDependency
    {
        public UserKeywordSelectionRepository([System.Diagnostics.CodeAnalysis.NotNull] DreamContext context) : base(context)
        {
        }
    }
}



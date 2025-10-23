using System;
using Domain.DomainSearchs;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.DomainSearchs
{
    /// <summary>
    /// Repository for managing DomainSearch entity operations
    /// </summary>
    public class DomainSearchRepository : GenericRepository<DomainSearch, int>, ITransientDependency
    {
        public DomainSearchRepository([System.Diagnostics.CodeAnalysis.NotNull] DreamContext context) : base(context)
        {
        }
    }
}

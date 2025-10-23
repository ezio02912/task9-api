using System;
using Domain.DomainCheckDailys;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.DomainCheckDailys
{
    /// <summary>
    /// Repository for managing DomainCheckDaily entity operations
    /// </summary>
    public class DomainCheckDailyRepository : GenericRepository<DomainCheckDaily, int>, ITransientDependency
    {
        public DomainCheckDailyRepository([System.Diagnostics.CodeAnalysis.NotNull] DreamContext context) : base(context)
        {
        }
    }
}

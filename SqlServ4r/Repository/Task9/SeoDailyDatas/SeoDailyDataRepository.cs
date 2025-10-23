using Domain.Task9.SeoDailyDatas;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.Task9.SeoDailyDatas
{
    /// <summary>
    /// Repository for managing SeoDailyData entity operations
    /// </summary>
    public class SeoDailyDataRepository : GenericRepository<SeoDailyData, int>, ITransientDependency
    {
        public SeoDailyDataRepository([System.Diagnostics.CodeAnalysis.NotNull] DreamContext context) : base(context)
        {
        }
    }
}

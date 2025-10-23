using System;
using Domain.FootballSchedules;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;
using System.Linq;

namespace SqlServ4r.Repository.FootballSchedules
{
    public class FootballScheduleRepository  : GenericRepository<FootballSchedule, int>, ITransientDependency
    {
        public FootballScheduleRepository([System.Diagnostics.CodeAnalysis.NotNull] DreamContext context) : base(context)
        {
        }
    }
}
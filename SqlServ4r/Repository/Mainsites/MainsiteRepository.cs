using System;
using Domain.Mainsites;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.Mainsites
{
    public class MainsiteRepository :  GenericRepository<Mainsite, int>, ITransientDependency
    {
        public MainsiteRepository([System.Diagnostics.CodeAnalysis.NotNull] DreamContext context) : base(context)
        {
        }
    }
}
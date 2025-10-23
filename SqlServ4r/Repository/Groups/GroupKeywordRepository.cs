using System;
using Domain.GroupKeywords;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.GroupKeywords
{
    public class GroupKeywordRepository :  GenericRepository<GroupKeyword, int>, ITransientDependency
    {
        public GroupKeywordRepository([System.Diagnostics.CodeAnalysis.NotNull] DreamContext context) : base(context)
        {
        }
    }
}
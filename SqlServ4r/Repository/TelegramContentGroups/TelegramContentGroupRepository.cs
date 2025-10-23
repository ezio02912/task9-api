using System;
using Domain.TelegramBots;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.TelegramContentGroups
{
    public class TelegramContentGroupRepository :  GenericRepository<TelegramContentGroup, int>, ITransientDependency
    {
        public TelegramContentGroupRepository([System.Diagnostics.CodeAnalysis.NotNull] DreamContext context) : base(context)
        {
        }
    }
}
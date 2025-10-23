using System;
using Domain.GreetingCards;
using Domain.PicDomainAssignments;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.PicDomainAssignments
{
    public class PicDomainAssignmentRepository :  GenericRepository<PicDomainAssignment, int>, ITransientDependency
    {
        public PicDomainAssignmentRepository([System.Diagnostics.CodeAnalysis.NotNull] DreamContext context) : base(context)
        {
        }
    }
}
using System;
using Domain.Brands;
using JetBrains.Annotations;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.Brands
{
    public class BrandRepository :  GenericRepository<Brand, int>, ITransientDependency
    {
        public BrandRepository([System.Diagnostics.CodeAnalysis.NotNull] DreamContext context) : base(context)
        {
        }
    }
}
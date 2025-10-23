using Contract.Base;
using Contract.Brands;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.Repository.Brands;
using Volo.Abp.DependencyInjection;

namespace Application.Brands
{
    public class BrandService : ServiceBase, IBrandService,ITransientDependency
    {
        private readonly BrandRepository _brandRepository;

        public BrandService(BrandRepository brandRepository) => 
        (_brandRepository) = (brandRepository);
        
        public async Task<ResponseHttpBaseList<BrandDto>> GetListAsync()
        {
            var dataList = new ResponseHttpBaseList<BrandDto>();
            try
            {
                var query = _brandRepository.GetQueryable();
                dataList.Data = await query.Select(x => new BrandDto
                {
                    Id = x.Id,
                    Name = x.Name
                }).ToListAsync();
                dataList.Total = dataList.Data.Count;
                return dataList;
            }
            catch (Exception ex)
            {
                dataList.Message = ex.Message;
                return dataList;
            }
        }
    }
}
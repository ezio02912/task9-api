using Contract.Base;
using Contract.Brands;

namespace Application.Brands
{
    public interface IBrandService
    {
        Task<ResponseHttpBaseList<BrandDto>> GetListAsync();
    }
}
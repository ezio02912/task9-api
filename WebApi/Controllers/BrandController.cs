using Application.Brands;
using Application.KeywordRankings;
using Contract.Base;
using Contract.Brands;
using Contract.KeywordRankings;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/brand/")]
    public class BrandController : ControllerBase
    {
        private readonly BrandService _brandService;

        public BrandController(BrandService brandService) => _brandService = brandService;

        [HttpGet]
        [Route("get-list")]
        public async Task<ResponseHttpBaseList<BrandDto>> GetList()
        {
            return await _brandService.GetListAsync();
        }
    }
}

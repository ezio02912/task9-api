using Application.Brands;
using Application.Groups;
using Application.KeywordRankings;
using Contract.Base;
using Contract.Brands;
using Contract.Groups;
using Contract.KeywordRankings;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/group/")]
    public class GroupController : ControllerBase
    {
        private readonly GroupService _groupService;

        public GroupController(GroupService groupService) => _groupService = groupService;

        [HttpGet]
        [Route("get-list/{brandId}")]
        public async Task<ResponseHttpBaseList<GroupDto>> GetList(int brandId)
        {
            return await _groupService.GetListAsync(brandId);
        }

        [HttpPost]
        [Route("import-excel")]
        public async Task<ResponseHttpBaseBool> ImportExcel(ImportRequestBase req)
        {
            return await _groupService.ImportExcelAsync(req);
        }
    }
}

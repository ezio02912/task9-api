using Application.Brands;
using Application.GroupKeywords;
using Application.KeywordRankings;
using Contract.Base;
using Contract.GroupKeywords;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/group-keyword/")]
    public class GroupKeywordController : ControllerBase
    {
        private readonly GroupKeywordService _groupKeywordService;

        public GroupKeywordController(GroupKeywordService groupKeywordService) => _groupKeywordService = groupKeywordService;

        [HttpGet]
        [Route("get-list/{groupId}")]
        public async Task<ResponseHttpBaseList<GroupKeywordDto>> GetList(int groupId)
        {
            return await _groupKeywordService.GetListAsync(groupId);
        }

        [HttpPost]
        [Route("import-excel")]
        public async Task<ResponseHttpBaseBool> ImportExcel(ImportRequestBase req)
        {
            return await _groupKeywordService.ImportExcelAsync(req);
        }
    }
}

using Application.Keywords;
using Contract.Base;
using Contract.Keywords;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/keyword/")]
    public class KeywordController : ControllerBase
    {
        private readonly IKeywordService _keywordService;

        public KeywordController(IKeywordService keywordService)
        {
            _keywordService = keywordService;
        }

        [HttpPost]
        [Route("get-list")]
        public async Task<ResponseHttpBaseList<KeywordDto>> GetList([FromBody] KeywordFilterDto filter)
        {
            return await _keywordService.GetListAsync(filter);
        }

        [HttpPost]
        [Route("get-list-with-user-count")]
        public async Task<ResponseHttpBaseList<KeywordWithUserCountDto>> GetListWithUserCount([FromBody] KeywordFilterDto filter)
        {
            return await _keywordService.GetListWithUserCountAsync(filter);
        }

        [HttpGet]
        [Route("get-by-id/{id}")]
        public async Task<ResponseHttpBase<KeywordDto>> GetById(long id)
        {
            return await _keywordService.GetByIdAsync(id);
        }

        [HttpPost]
        [Route("create")]
        public async Task<ResponseHttpBase<KeywordDto>> Create([FromBody] CreateUpdateKeywordDto input)
        {
            return await _keywordService.CreateAsync(input);
        }

        [HttpPost]
        [Route("update/{id}")]
        public async Task<ResponseHttpBase<KeywordDto>> Update(long id, [FromBody] CreateUpdateKeywordDto input)
        {
            return await _keywordService.UpdateAsync(id, input);
        }

        [HttpDelete]
        [Route("delete/{id}")]
        public async Task<ResponseHttpBaseBool> Delete(long id)
        {
            return await _keywordService.DeleteAsync(id);
        }

        [HttpPost]
        [Route("import-excel")]
        public async Task<ResponseHttpBaseBool> ImportExcel([FromBody] ImportRequestBase req)
        {
            return await _keywordService.ImportExcelAsync(req);
        }
    }
}



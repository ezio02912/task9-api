using Application.Keywords;
using Contract.Base;
using Contract.Keywords;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/keyword-monthly-metric/")]
    public class KeywordMonthlyMetricController : ControllerBase
    {
        private readonly IKeywordMonthlyMetricService _service;

        public KeywordMonthlyMetricController(IKeywordMonthlyMetricService service)
        {
            _service = service;
        }

        [HttpGet]
        [Route("get-list/{keywordId}")]
        public async Task<ResponseHttpBaseList<KeywordMonthlyMetricDto>> GetList(long keywordId)
        {
            return await _service.GetListAsync(keywordId);
        }

        [HttpPost]
        [Route("upsert")]
        public async Task<ResponseHttpBase<KeywordMonthlyMetricDto>> Upsert([FromBody] CreateUpdateKeywordMonthlyMetricDto input)
        {
            return await _service.UpsertAsync(input);
        }

        [HttpDelete]
        [Route("delete/{keywordId}/{yearMonth}")]
        public async Task<ResponseHttpBaseBool> Delete(long keywordId, string yearMonth)
        {
            return await _service.DeleteAsync(keywordId, yearMonth);
        }

        [HttpPost]
        [Route("import-excel")]
        public async Task<ResponseHttpBaseBool> ImportExcel([FromBody] ImportRequestBase req)
        {
            return await _service.ImportExcelAsync(req);
        }
    }
}



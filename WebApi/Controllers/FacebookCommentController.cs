using Application;
using Contract.Base;
using Contract;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/facebook-comment/")]
    public class FacebookCommentController : ControllerBase
    {
        private readonly FacebookCommentService _facebookCommentService;

        public FacebookCommentController(FacebookCommentService facebookCommentService) => _facebookCommentService = facebookCommentService;

        [HttpPost]
        [AllowAnonymous]
        [Route("get-list")]
        public async Task<ApiResponseBase<List<FacebookCommentDto>>> GetList(BaseFilterPagingDto? filter)
        {
            var response = new ApiResponseBase<List<FacebookCommentDto>>();
            response = await _facebookCommentService.GetListAsync(filter);
            return response;
        }

        [HttpPost]
        [Route("create")]
        public async Task<ApiResponseBase<FacebookCommentDto>> Create(FacebookCommentDto dto)
        {
            return await _facebookCommentService.CreateAsync(dto);
        }
        [HttpPost]
        [AllowAnonymous]
        [Route("create-list")]
        public async Task<ApiResponseBase<bool>> CreateList(List<FacebookCommentDto> dtos)
        {
            return await _facebookCommentService.CreateListAsync(dtos);
        }


        [HttpPost]
        [Route("export-excel")]
        public async Task<IActionResult> ExportExcelAsync(BaseFilterPagingDto filter)
        {
            var result = await _facebookCommentService.ExportExcelAsync(filter);
            
            if (!result.Status)
            {
                return BadRequest(result.Message);
            }

            var fileName = $"Facebook_Comment_Report_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            return File(result.Data, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
    }
}

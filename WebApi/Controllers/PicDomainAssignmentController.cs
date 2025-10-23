using Application.PicDomainAssignments;
using Contract.Base;
using Contract.PicDomainAssignments;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/pic-domain-assignment/")]
    public class PicDomainAssignmentController
    {
        private PicDomainAssignmentService _picDomainAssignmentService;

        public PicDomainAssignmentController(PicDomainAssignmentService picDomainAssignmentService)
        {
            _picDomainAssignmentService = picDomainAssignmentService;
        }

        [HttpPost]
        [Route("get-list")]
        public async Task<ResponseHttpBaseList<PicDomainAssignmentDto>> GetList(PicDomainAssignmentFilter filter)
        {
            return await _picDomainAssignmentService.GetListAsync(filter);
        }

        [HttpGet]
        [Route("get-pic-list")]
        public async Task<ResponseHttpBaseList<string>> GetPicList()
        {
            return await _picDomainAssignmentService.GetPicListAsync(string.Empty);
        }

        [HttpPost]
        [Route("import-excel")]
        public async Task<ResponseHttpBaseBool> ImportExcel(PicDomainAssignmentImportRequest input)
        {
            return await _picDomainAssignmentService.ImportExcelAsync(input);
        }

    }
}

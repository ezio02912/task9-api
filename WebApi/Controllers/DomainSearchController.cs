using Application.DomainSearchs;
using Contract;
using Contract.DomainSearchs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    /// <summary>
    /// Controller for managing DomainSearch operations
    /// </summary>
    [ApiController]
    [Route("api/domain-search/")]
    public class DomainSearchController : ControllerBase
    {
        private readonly IDomainSearchService _domainSearchService;

        public DomainSearchController(IDomainSearchService domainSearchService) => 
            _domainSearchService = domainSearchService;

        [HttpPost]
        [Route("get-list")]
        public async Task<ApiResponseBase<List<DomainSearchDto>>> GetListAsync([FromBody] DomainSearchFilterDto filter)
        {
            return await _domainSearchService.GetListAsync(filter);
        }

        /// <summary>
        /// Get domain search by ID
        /// </summary>
        /// <param name="id">Domain search ID</param>
        /// <returns>Domain search details</returns>
        [HttpGet]
        [Route("get-by-id/{id}")]
        public async Task<ApiResponseBase<DomainSearchDto>> GetById(int id)
        {
            return await _domainSearchService.GetByIdAsync(id);
        }

        /// <summary>
        /// Create new domain search
        /// </summary>
        /// <param name="input">Domain search data</param>
        /// <returns>Created domain search</returns>
        [HttpPost]
        [Route("create")]
        public async Task<ApiResponseBase<DomainSearchDto>> Create([FromBody] CreateUpdateDomainSearchDto input)
        {
            return await _domainSearchService.CreateAsync(input);
        }
        [HttpPost]
        [Route("create-many")]
        public async Task<ApiResponseBase<bool>> CreateMany([FromBody] List<CreateUpdateDomainSearchDto> inputs)
        {
            return await _domainSearchService.CreateListAsync(inputs);
        }

        /// <summary>
        /// Update existing domain search
        /// </summary>
        /// <param name="id">Domain search ID</param>
        /// <param name="input">Updated domain search data</param>
        /// <returns>Updated domain search</returns>
        [HttpPut]
        [Route("update/{id}")]
        public async Task<ApiResponseBase<bool>> Update(int id, [FromBody] CreateUpdateDomainSearchDto input)
        {
            return await _domainSearchService.UpdateAsync(id, input);
        }

        /// <summary>
        /// Delete domain search
        /// </summary>
        /// <param name="id">Domain search ID</param>
        /// <returns>Deletion result</returns>
        [HttpDelete]
        [Route("delete/{id}")]
        public async Task<ApiResponseBase<bool>> Delete(int id)
        {
            return await _domainSearchService.DeleteAsync(id);
        }
    }
}

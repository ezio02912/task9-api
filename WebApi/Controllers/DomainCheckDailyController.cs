using Application.DomainCheckDailys;
using Contract;
using Contract.DomainCheckDailys;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    /// <summary>
    /// Controller for managing DomainCheckDaily operations
    /// </summary>
    [ApiController]
    [Route("api/domain-check-daily/")]
    [AllowAnonymous]
    public class DomainCheckDailyController : ControllerBase
    {
        private readonly IDomainCheckDailyService _domainCheckDailyService;

        public DomainCheckDailyController(IDomainCheckDailyService domainCheckDailyService) => 
            _domainCheckDailyService = domainCheckDailyService;

        /// <summary>
        /// Get list of domain check dailies with filtering and pagination
        /// </summary>
        /// <param name="filter">Filter and pagination parameters</param>
        /// <returns>List of domain check dailies</returns>
        [HttpPost]
        [Route("get-list")]
        public async Task<ApiResponseBase<List<DomainCheckDailyDto>>> GetListAsync([FromBody] DomainCheckDailyFilterDto filter)
        {
            return await _domainCheckDailyService.GetListAsync(filter);
        }

        /// <summary>
        /// Get domain check daily by ID
        /// </summary>
        /// <param name="id">Domain check daily ID</param>
        /// <returns>Domain check daily details</returns>
        [HttpGet]
        [Route("get-by-id/{id}")]
        public async Task<ApiResponseBase<DomainCheckDailyDto>> GetById(int id)
        {
            return await _domainCheckDailyService.GetByIdAsync(id);
        }

        /// <summary>
        /// Create new domain check daily
        /// </summary>
        /// <param name="input">Domain check daily data</param>
        /// <returns>Created domain check daily</returns>
        [HttpPost]
        [Route("create")]
        public async Task<ApiResponseBase<DomainCheckDailyDto>> Create([FromBody] CreateUpdateDomainCheckDailyDto input)
        {
            return await _domainCheckDailyService.CreateAsync(input);
        }

        /// <summary>
        /// Create multiple domain check dailies
        /// </summary>
        /// <param name="inputs">List of domain check daily data</param>
        /// <returns>Creation result</returns>
        [HttpPost]
        [Route("create-many")]
        public async Task<ApiResponseBase<bool>> CreateMany([FromBody] List<CreateUpdateDomainCheckDailyDto> inputs)
        {
            return await _domainCheckDailyService.CreateListAsync(inputs);
        }

        /// <summary>
        /// Update existing domain check daily
        /// </summary>
        /// <param name="id">Domain check daily ID</param>
        /// <param name="input">Updated domain check daily data</param>
        /// <returns>Update result</returns>
        [HttpPut]
        [Route("update/{id}")]
        public async Task<ApiResponseBase<bool>> Update(int id, [FromBody] CreateUpdateDomainCheckDailyDto input)
        {
            return await _domainCheckDailyService.UpdateAsync(id, input);
        }

        /// <summary>
        /// Delete domain check daily
        /// </summary>
        /// <param name="id">Domain check daily ID</param>
        /// <returns>Deletion result</returns>
        [HttpDelete]
        [Route("delete/{id}")]
        public async Task<ApiResponseBase<bool>> Delete(int id)
        {
            return await _domainCheckDailyService.DeleteAsync(id);
        }
    }
}

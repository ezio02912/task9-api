using Application.Identity.UserManager;
using Contract;
using Contract.Identity.UserManager;
using Contract.Uploads;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/user/")]
    [Authorize]
    public class UserController : ControllerBase
    {
        private IUserManagerService _userManagerService;
        private IConfiguration _configuration;

        public UserController(IUserManagerService userManagerService, IConfiguration configuration)
        {
            _userManagerService = userManagerService;
            _configuration = configuration;
        }

        [HttpGet]
        [Route("get-list-with-nav")]
        public async Task<List<UserWithNavigationPropertiesDto>> GetListWithNavigationAsync()
        {
            return await _userManagerService.GetListWithNavigationAsync();
        }

        [HttpPost]
        [Route("get-basic-info-users-with-navigation-properties")]
        public async Task<List<UserBasicInfoDto>> GetBasicInfoUsersWithNavigationAsync(
            PhoneBookFilter filter
        )
        {
            return await _userManagerService.GetBasicInfoUsersWithNavigationAsync(filter);
        }

        [HttpGet]
        [Route("get-with-nav-properties/{id}")]
        public async Task<UserWithNavigationPropertiesDto> GetWithNavigationProperties(int id)
        {
            return await _userManagerService.GetWithNavigationProperties(id);
        }

        [HttpPost]
        [Route("create-user-with-roles")]
        public async Task<UserDto> CreateUserWithNavigationPropertiesAsync(CreateUserDto input)
        {
            return await _userManagerService.CreateUserWithNavigationPropertiesAsync(input);
        }

        [HttpPost]
        [Route("update-user-with-roles/{id}")]
        public async Task<UserDto> UpdateUserWithNavigationPropertiesAsync(
            UpdateUserDto input,
            int id
        )
        {
            return await _userManagerService.UpdateUserWithNavigationPropertiesAsync(input, id);
        }

        [HttpPost]
        [Route("update-basic-info-from-doctor-info/{id}")]
        public async Task<UserDto> UpdateBasicInfoFromDoctorInfo(UpdateUserDto input, int id)
        {
            return await _userManagerService.UpdateBasicInfoFromDoctorInfo(input, id);
        }

        [HttpPost]
        [Route("delete-with-nav")]
        public async Task DeleteWithNavigationAsync(int id)
        {
            await _userManagerService.DeleteWithNavigationAsync(id);
        }

        [HttpGet]
        public async Task<List<UserDto>> GetListAsync()
        {
            return await _userManagerService.GetListAsync();
        }

        [HttpGet]
        [Route("get-basic-user-info")]
        public async Task<List<UserIdentityDto>> GetBasicUserInfosAsync()
        {
            return await _userManagerService.GetBasicUserInfosAsync();
        }

        [HttpGet]
        [Route("get-basic-seo-user-info")]
        public async Task<List<UserIdentityDto>> GetBasicUserInfoNotPatientAsync([FromQuery] int? userId = null, [FromQuery] string? role = null)
        {
            return await _userManagerService.GetBasicSeoUserInfosAsync(userId, role);
        }

        private int? GetCurrentUserId()
        {
            // Try different claim types for user ID
            var userIdClaim = HttpContext.User.FindFirst("sub") ?? 
                             HttpContext.User.FindFirst("userId") ?? 
                             HttpContext.User.FindFirst("primarysid") ??
                             HttpContext.User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/primarysid");
            return userIdClaim != null && int.TryParse(userIdClaim.Value, out var userId) ? userId : null;
        }

        private string? GetCurrentUserRole()
        {
            // Try different claim types for role
            var roleClaim = HttpContext.User.FindFirst("role") ?? 
                           HttpContext.User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role");
            return roleClaim?.Value;
        }

        [HttpPost]
        public async Task<UserDto> CreateAsync(CreateUserDto input)
        {
            return await _userManagerService.CreateAsync(input);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<UserDto> UpdateAsync(UpdateUserDto input, int id)
        {
            return await _userManagerService.UpdateAsync(input, id);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task DeleteAsync(int id)
        {
            await _userManagerService.DeleteAsync(id);
        }

        [HttpPost]
        [Route("sign-in")]
        [AllowAnonymous]
        public async Task<TokenDto> SignInAsync(UserModel input)
        {
            return await _userManagerService.SignInAsync(input);
        }

        [HttpPost]
        [Route("sign-up")]
        [AllowAnonymous]
        public async Task<UserDto> SignUpAsync(CreateUserDto input)
        {
            return await _userManagerService.SignUpAsync(input);
        }

        [HttpPost]
        [Route("update-profile")]
        public async Task<UserDto> UpdateProfile(UpdateUserProfileRequestDto input)
        {
            return await _userManagerService.UpdateProfile(input);
        }
        
        [AllowAnonymous]
        [HttpPost]
        [Route("set-password")]
        public async Task<bool> SetNewPasswordAsync(NewUserPasswordDto input)
        {
            return await _userManagerService.SetNewPasswordAsync(input);
        }

        [HttpPost]
        [Route("refresh-token")]
        [AllowAnonymous]
        public async Task<TokenDto> RefreshTokenAsync(TokenModel token)
        {
            return await _userManagerService.RefreshTokenAsync(token);
        }

        [HttpGet]
        [Route("get-with-roles/{roleName}")]
        public async Task<List<UserDto>> GetListByRoles(string roleName)
        {
            UserFilterPagingModel filter = new UserFilterPagingModel();

            filter.RoleName = roleName;
            filter.Take = 0;
            return await _userManagerService.GetListByRoles(filter);
        }

        [HttpGet]
        [Route("get-with-roles/{createBy}/{roleName}")]
        public async Task<List<UserDto>> GetListByRoles(string createBy, string roleName)
        {
            UserFilterPagingModel filter = new UserFilterPagingModel();

            filter.RoleName = roleName;
            filter.CreatedBy =
                int.TryParse(createBy, out int userId) && userId != null ? userId : null;
            filter.Take = 0;

            return await _userManagerService.GetListByRoles(filter);
        }

        [ApiExplorerSettings(IgnoreApi = true)]
        public Task<List<UserDto>> GetListByRoles(UserFilterPagingModel? filter = null)
        {
            throw new NotImplementedException();
        }

        [HttpPost]
        [Route("get-with-filters")]
        public async Task<ApiResponseBase<List<UserDto>>> GetListByFilterAsync(
            UserFilterPagingModel filter
        )
        {
            return await _userManagerService.GetListByFilterAsync(filter);
        }

        [HttpPost]
        [Route("sign-out")]
        public async Task Logout(UserLogOutModel input)
        {
            await _userManagerService.Logout(input);
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("sign-out-website")]
        public async Task LogoutWebsite(WebisteUserLogOutModel token)
        {
            await _userManagerService.LogoutWebsite(token);
        }

    }
}

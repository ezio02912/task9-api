using System.Linq.Dynamic.Core;
using Contract.Identity.UserManager;
using Core.Enum;
using Domain.Identity.Users;
using Domain.Positions;
using JetBrains.Annotations;
using Microsoft.EntityFrameworkCore;
using SqlServ4r.EntityFramework;
using SqlServ4r.RepGenerationPatten;
using Volo.Abp.DependencyInjection;

namespace SqlServ4r.Repository.Users
{
    public class UserRepository
        : GenericRepository<User, Guid>,
            ITransientDependency,
            IUserRepository
    {
        public UserRepository([System.Diagnostics.CodeAnalysis.NotNull] DreamContext context)
            : base(context) { }

        public bool 
         CheckDuplicateInformation( string userCode)
        {
            return _context.Users.Any(x => x.UserCode == userCode);
        }

        public 
            bool 
         CheckDuplicateInformation(string userCode, int id)
        {
            return _context.Users.Where(x => x.Id != id).Any(x => x.UserCode == userCode);
        }

        public async Task<List<UserWithNavigationProperties>> GetListWithNavigationProperties(
        )
        {
            var users = await _context.Users
                .Where(x => !x.IsDelete)
                .Include(u => u.Position)
                .ToListAsync();

            var result = new List<UserWithNavigationProperties>();

            foreach (var user in users)
            {
                var userRoles = await (
                    from roleUser in _context.UserRoles
                    join role in _context.Roles on roleUser.RoleId equals role.Id
                    where roleUser.UserId == user.Id
                    select role
                ).ToListAsync();

                var departments = await (
                    from department in _context.Departments
                    join departmentUser in _context.UserDepartments
                        on department.Id equals departmentUser.DepartmentId
                    where departmentUser.UserId == user.Id
                    select department
                ).ToListAsync();

                result.Add(new UserWithNavigationProperties
                {
                    User = user,
                    Position = user.Position,
                    RoleNames = userRoles.Select(r => r.Name).ToList(),
                    Roles = userRoles,
                    Departments = departments
                });
            }

            return result;
        }

        public async Task<List<User>> GetListByRoles(UserFilterPagingModel? filter = null)
        {
            bool isAdminUser = (
                from roleUser in _context.UserRoles
                join role in _context.Roles on roleUser.RoleId equals role.Id
                where
                    (
                        filter != null
                            ? !string.IsNullOrEmpty(filter.RoleName)
                                ? roleUser.UserId == filter.CreatedBy
                                    && role.Name == RoleClaimEnum.ADMIN.ToString()
                                : true
                            : true
                    )
                select role.Name
            ).Any();
            var query =
                from user in _context.Users.Where(x => !x.IsDelete)
                where
                    (
                        from roleUser in _context.UserRoles
                        join role in _context.Roles on roleUser.RoleId equals role.Id
                        where
                            (
                                filter != null
                                    ? !string.IsNullOrEmpty(filter.RoleName)
                                        ? roleUser.UserId == user.Id && role.Name == filter.RoleName
                                        : true
                                    : true
                            )
                        select role.Name
                    ).Any()
                    && (
                        filter != null && filter.CreatedBy != null
                            ? (user.CreatedBy == filter.CreatedBy || isAdminUser == true)
                            : true
                    )
                    && (
                        filter != null && !string.IsNullOrEmpty(filter.FullName)
                            ? ((user.FirstName + " " + user.LastName).Contains(filter.FullName))
                            : true
                    )
                    && (
                        filter != null && !string.IsNullOrEmpty(filter.UserCode)
                            ? ((user.UserCode).Contains(filter.UserCode))
                            : true
                    )
                    && (
                        filter != null && filter.Gender != null
                            ? ((user.Gender).Equals(filter.Gender))
                            : true
                    )
                select user;

            List<User> result = new List<User>();
            if (filter != null && filter.Take > 0)
            {
                int count = query.Count();
                result = await query.Skip(filter.Skip).Take(filter.Take).ToListAsync();
            }
            else
            {
                result = await query.ToListAsync();
            }

            return result;
        }

        public async Task<List<UserBasicInfoDto>> GetUserBasicInfoWithNavigationProperties(
            string? text
        )
        {
            var rolePatient = await _context
                .Roles.AsNoTracking()
                .FirstOrDefaultAsync(s => s.Code == RoleClaimEnum.PATIENT.ToString());

            var query =
                from user in _context
                    .Users.Where(x => !x.IsDelete && x.IsActive)
                    .WhereIf(
                        !text.IsNullOrWhiteSpace(),
                        x => x.FirstName.Contains(text) || x.LastName.Contains(text)
                    )
                where
                    _context.UserRoles.Count(x => x.UserId == user.Id && x.RoleId == rolePatient.Id)
                    == 0
                select new UserBasicInfoDto()
                {
                    Id = user.Id,
                    FullName = user.FirstName + " " + user.LastName,
                    Gender = user.Gender,
                    DOB = user.DOB,
                    UserCode = user.UserCode,
                    PhoneNumber = user.PhoneNumber,
                    AvatarURL = user.AvatarURL,
                    Position = user.Position.Name,
                    Departments = (
                        from department in _context.Departments
                        join departmentUser in _context.UserDepartments
                            on department.Id equals departmentUser.DepartmentId
                        where departmentUser.UserId == user.Id
                        select department
                    )
                        .Select(x => x.Name)
                        .ToList()
                };

            return await query.ToListAsync();
        }

        public async Task<UserWithNavigationProperties> GetWithNavigationProperties(int id)
        {
            var query =
                from user in _context.Users.Where(x => x.Id == id)
                select new UserWithNavigationProperties
                {
                    User = user,
                    RoleNames = (
                        from roleUser in _context.UserRoles
                        join role in _context.Roles on roleUser.RoleId equals role.Id
                        where roleUser.UserId == user.Id
                        select role.Name
                    ).ToList(),
                    Position = (
                        from position in _context.Positions
                        where position.Id == user.PositionId
                        select position
                    ).FirstOrDefault(),
                    Departments = (
                        from department in _context.Departments
                        join departmentUser in _context.UserDepartments
                            on department.Id equals departmentUser.DepartmentId
                        where departmentUser.UserId == user.Id
                        select department
                    ).ToList()
                };

            return await query.FirstOrDefaultAsync() ?? new UserWithNavigationProperties();
        }
    }
}

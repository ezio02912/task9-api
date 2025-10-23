using Core.Enum;
using Domain.AppHistories;
using Domain.Positions;
using Domain.UserDepartments;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Identity.Users
{
    public class User : IdentityUser<int>
    {
        public string UserCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public Gender Gender { get; set; } = Gender.Unknown;
        public DateTime DOB { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
        public bool IsDelete { get; set; }
        public string? RefreshToken { get; set; }
        public string? AvatarURL { get; set; }
        public string? Address { get; set; }
        public int? DependsId { get; set; }
        public User? UserDepend { get; set; }
        public int? Relationship { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime ModifiedDate { get; set; } = DateTime.Now;
        public int? CreatedBy { get; set; }
        public int? ModifiedBy { get; set; }
        public List<AppHistory> AppHistoryUsers { get; set; }


        public int? PositionId { get; set; }
        [ForeignKey("PositionId")]
        public Position Position { get; set; }

        public List<UserDepartment> UserDepartments { get; set; }
    }
}

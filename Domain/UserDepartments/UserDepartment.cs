using System;
using Domain.Departments;
using Domain.Identity.Users;

namespace Domain.UserDepartments
{
    public class UserDepartment
    {
        public int Id { get; set; } 
        public int UserId { get; set; }
        public int DepartmentId { get; set;}
        
        public User User { get; set; }
        public Department Department { get; set; }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAdminApp.Models
{
    public class User
    {
        public int Id { get; set; }
        public string LastName { get; set; } = "";
        public string FirstName { get; set; } = "";
        public string? MiddleName { get; set; }
        public string Email { get; set; } = "";
        public string Login { get; set; } = "";
        public string Role { get; set; } = "";
        public int RoleId { get; set; }
        public string? GroupName { get; set; }
        public int? GroupId { get; set; }
        public string FullName => $"{LastName} {FirstName} {MiddleName ?? ""}".Trim();
    }

    public class CreateUserDto
    {
        public string LastName { get; set; } = "";
        public string FirstName { get; set; } = "";
        public string? MiddleName { get; set; }
        public string Email { get; set; } = "";
        public string Login { get; set; } = "";
        public string Password { get; set; } = "";
        public int RoleId { get; set; }
        public int? GroupId { get; set; }
    }

    public class UpdateUserDto
    {
        public string? LastName { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? Email { get; set; }
        public string? Login { get; set; }
        public string? Password { get; set; }
        public int? RoleId { get; set; }
        public int? GroupId { get; set; }
    }
}

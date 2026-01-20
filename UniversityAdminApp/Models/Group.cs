using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAdminApp.Models
{
    public class Group
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Code { get; set; } = "";
        public int? TeacherId { get; set; }
        public string? TeacherName { get; set; }
        public int StudentCount { get; set; }
        public List<UserShort> Students { get; set; } = new();
    }

    public class UserShort
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Role { get; set; } = "";
        public string? GroupName { get; set; }
    }

    public class CreateGroupDto
    {
        public string Name { get; set; } = "";
        public string Code { get; set; } = "";
        public int? TeacherId { get; set; }
    }
}

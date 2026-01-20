using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAdminApp.Models
{
    public class Subject
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Code { get; set; } = "";
        public string? Description { get; set; }
        public int? TeacherId { get; set; }
        public string? TeacherName { get; set; }
        public int? GroupId { get; set; }
        public string? GroupName { get; set; }
        public DateTime CreatedAt { get; set; }
        public int FileCount { get; set; }
    }

    public class CreateSubjectDto
    {
        public string Name { get; set; } = "";
        public string Code { get; set; } = "";
        public string? Description { get; set; }
        public int? TeacherId { get; set; }
        public int? GroupId { get; set; }
    }

    public class UpdateSubjectDto
    {
        public string? Name { get; set; }
        public string? Code { get; set; }
        public string? Description { get; set; }
        public int? TeacherId { get; set; }
        public int? GroupId { get; set; }
    }
}

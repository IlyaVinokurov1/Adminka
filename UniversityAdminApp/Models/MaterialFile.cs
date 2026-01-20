using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAdminApp.Models
{
    public class MaterialFile
    {
        public int Id { get; set; }
        public string OriginalFileName { get; set; } = "";
        public string FilePath { get; set; } = "";
        public string FileType { get; set; } = "";
        public long FileSize { get; set; }
        public string ReadableFileSize { get; set; } = "";
        public string? Description { get; set; }
        public int SubjectId { get; set; }
        public string SubjectName { get; set; } = "";
        public int UploadedById { get; set; }
        public string UploadedByName { get; set; } = "";
        public DateTime UploadedAt { get; set; }
    }
}

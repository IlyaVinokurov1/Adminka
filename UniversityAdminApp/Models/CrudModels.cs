using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAdminApp.Models
{
    public class ComboBoxItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public override string ToString() => Name;
    }
    public class UploadFileRequest
    {
        public int SubjectId { get; set; }
        public string FilePath { get; set; } = "";
        public string Description { get; set; } = "";
    }
}

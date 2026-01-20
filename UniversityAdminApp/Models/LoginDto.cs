using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAdminApp.Models
{
    public class LoginDto
    {
        public string Login { get; set; } = "";
        public string Password { get; set; } = "";
    }

    public class LoginResponse
    {
        public User? User { get; set; }
        public string Message { get; set; } = "";
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Core.DTOs.Authentication
{
    public class PasswordHashRequestDto
    {
        public string FirstName { get; set; }
        public string Password { get; set; }
    }
}

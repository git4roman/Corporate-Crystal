using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CorporateERP.Core.src.RoleFeature;

namespace CorporateERP.Core.src.UserFeature
{
    public class UserCreateDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Location { get; set; }
        public string PhoneNumber { get; set; }
        public string Gender { get; set; }
        public RoleEntity Role { get; set; }
        public string Username { get; set; }
    }
}

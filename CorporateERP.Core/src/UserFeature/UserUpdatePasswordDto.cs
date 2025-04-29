using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorporateERP.Core.src.UserFeature
{
    public class UserUpdatePasswordDto
    {
        public int Id { get; set; }
        public string NewPassword { get; set; }
    }
}

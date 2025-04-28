using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorporateERP.Core.src.UserFeature
{
    public class UserUpdateDto: UserCreateDto
    {
        public int Id { get; set; }
        public int RoleId { get; set; }
    }
}

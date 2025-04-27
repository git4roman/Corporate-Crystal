using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorporateERP.Core.src.RoleFeature
{
    public class RoleNotFoundException  : Exception
    {
        public RoleNotFoundException(int id)
        {
            RoleId=id;
        }
        public int RoleId { get; }

        public override string Message => $"Role with {this.RoleId} not found.";
    }
}

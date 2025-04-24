using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorporateERP.Core.src.CompanyGroupFeature
{
    public class CompanyGroupNotFoundException  : Exception
    {
        public CompanyGroupNotFoundException(int id)
        {
            CompanyGroupId=id;
        }
        public int CompanyGroupId { get; }

        public override string Message => $"Company Group with {this.CompanyGroupId} not found.";
    }
}

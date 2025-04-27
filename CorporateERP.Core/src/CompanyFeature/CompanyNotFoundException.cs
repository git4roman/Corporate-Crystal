using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorporateERP.Core.src.CompanyFeature
{
    public class CompanyNotFoundException  : Exception
    {
        public CompanyNotFoundException(int id)
        {
            CompanyId=id;
        }
        public int CompanyId { get; }

        public override string Message => $"Company  with {this.CompanyId} not found.";
    }
}

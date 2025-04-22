using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorporateERP.Core.src.CompanyGroupFeature
{
    public class CompanyGroupStatus
    {
        private CompanyGroupStatus(string name)
        {
            Name = name;
        }
        public string Name {  get; }

        public static CompanyGroupStatus Active=new CompanyGroupStatus("Active");
        public static CompanyGroupStatus InActive=new CompanyGroupStatus("InActive");

    }
}

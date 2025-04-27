using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorporateERP.Core.src.CompanyFeature
{
    public class CompanyCreateDto
    {
        //public int Id { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public int CompanyGroupId { get; set; }
    }
}

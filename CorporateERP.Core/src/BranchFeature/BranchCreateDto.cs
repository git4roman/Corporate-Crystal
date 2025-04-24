using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorporateERP.Core.src.BranchFeature
{
    public class BranchCreateDto
    {
        public string Name {  get; set; }
        public string Location { get; set; }
        public int CompanyId { get; set; }
    }
}

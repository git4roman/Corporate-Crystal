using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CorporateERP.Core.src.Entities;

namespace CorporateERP.Core.src.BranchFeature
{
    public class BranchEntity
    {
        protected BranchEntity() { }  
        public BranchEntity(string name, string location, int companyId)
        {
            
            Name = name;
            Location = location;
            CompanyId = companyId;
        }
        public int Id { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public DateOnly DateOnly { get; set; }
        public TimeOnly TimeOnly { get; set; }
        public int CompanyId { get; set; }
        public virtual CompanyEntity Company { get; set; }
    }
}

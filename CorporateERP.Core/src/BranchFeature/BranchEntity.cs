using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CorporateERP.Core.src.CompanyFeature;

namespace CorporateERP.Core.src.BranchFeature
{
    public class BranchEntity
    {
        public const string Active = "Active";
        public const string InActive = "InActive";
        protected BranchEntity() { }  
        public BranchEntity(string name, string location, int companyId)
        {
            
            Name = name;
            Location = location;
            CompanyId = companyId;
            Status = Active;
        }
        public int Id { get; protected set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public string Status { get; protected set; }
        public DateOnly CreatedDate { get; set; }
        public TimeOnly CreatedTime { get; set; }
        public int CompanyId { get; set; }
        public CompanyEntity Company { get; set; }

        public void Activate()
        {
            Status = Active;
        }
        public void Deactivate()
        {
            Status = InActive;
        }

        public bool IsActive()
        {
            return Status == Active;
        }
    }
}

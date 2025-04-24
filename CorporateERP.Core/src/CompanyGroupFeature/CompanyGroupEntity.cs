using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorporateERP.Core.src.CompanyGroupFeature
{
    public class CompanyGroupEntity
    {
        public const string Active = "Active";
        public const string InActive = "InActive";
        protected CompanyGroupEntity()
        {
            
        }
        public CompanyGroupEntity(string name,string location)
        {
            Name = name;
            Location = location;
            Status=Active;
            CreatedDate = DateOnly.FromDateTime(DateTime.Now);
            CreatedTime = TimeOnly.FromDateTime(DateTime.Now);
        }
        public int Id   { get; protected set; }
        public string Name { get; set; }
        public string Location { get; set; }

        public string Status { get; protected set; }
        public DateOnly CreatedDate { get; protected set; }
        public TimeOnly CreatedTime { get; protected set; }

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

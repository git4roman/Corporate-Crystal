using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CorporateERP.Core.src.CompanyGroupFeature;

namespace CorporateERP.Core.src.CompanyFeature
{
    public class CompanyEntity
    {
        public const string Active = "Active";
        public const string InActive = "InActive";

        protected CompanyEntity()
        {

        }
        public CompanyEntity(string name,string location,int companyGroupId) 
        {
            Name=name;
            Location = location;
            CompanyGroupId = companyGroupId;
            Status = Active;
        }
        public int Id { get; protected set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public string Status { get; protected set; }
        public DateOnly CreatedDate { get; protected set; }
        public TimeOnly CreatedTime { get; protected set; }
        public int CompanyGroupId { get; set; }
        public virtual CompanyGroupEntity CompanyGroup {  get; set; }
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

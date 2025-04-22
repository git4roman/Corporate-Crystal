using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CorporateERP.Core.src.CompanyGroupFeature;

namespace CorporateERP.Core.src.Entities
{
    public class CompanyEntity
    {
       
        protected CompanyEntity()
        {

        }
        public CompanyEntity(string name,string location,int companyGroupId) {
            Name=name;
            Location = location;
            CompanyGroupId = companyGroupId;
        }
        public int Id { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public DateOnly DateOnly { get; set; }
        public TimeOnly TimeOnly { get; set; }
        public int CompanyGroupId { get; set; }
        public virtual CompanyGroupEntity CompanyGroup {  get; set; }

    }
}

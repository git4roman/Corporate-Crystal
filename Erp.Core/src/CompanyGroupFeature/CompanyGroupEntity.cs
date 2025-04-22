using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Erp.Core.CompanyGroupFeature
{
    public class CompanyGroupEntity
    {
        protected CompanyGroupEntity() { 
        }
        public CompanyGroupEntity(string name, string location)
        {
            Name = name;
            Location=location;
            CreatedDate = DateTime.Now;
        }
        public int Id { get; protected set; }
        public string Name { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public DateTime CreatedDate { get; protected set; }
    }
}

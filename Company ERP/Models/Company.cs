using System.ComponentModel.DataAnnotations.Schema;

namespace Company_ERP.Models
{
    public class Company
    {   
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Location { get; set; }= string.Empty;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public int CompanyGroupId { get; set; }
        public virtual CompanyGroup CompanyGroup { get; set; } = null!;
       

    }
}

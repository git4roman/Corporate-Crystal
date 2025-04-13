using System.ComponentModel.DataAnnotations.Schema;

namespace Company_ERP.Models
{
    public class Company
    {   
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Location { get; set; }= string.Empty;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public int CGroupId { get; set; }
        public virtual CGroup CGroup { get; set; } = null!;
        public virtual ICollection<Branch> Branches { get; set; }= new List<Branch>();


    }
}

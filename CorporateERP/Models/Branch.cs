using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CorporateERP.Models
{
    public class Branch
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Location { get; set; }= string.Empty;
        public DateTime CreatedDate { get; set; }= DateTime.UtcNow;
        public int CompanyId {  get; set; }
        public virtual Company Company { get; set; } = null!;
        public virtual ICollection<User> Users { get; set; } = new List<User>();
    }
}

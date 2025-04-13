using System.ComponentModel.DataAnnotations;

namespace Company_ERP.Models
{
    public class Role
    {
        public int Id { get; set; }
        [Required]
        public string RoleName { get; set; }=string.Empty;

    }
}

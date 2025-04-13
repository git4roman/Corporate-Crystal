using System.ComponentModel.DataAnnotations;

namespace Company_ERP.DTOs
{
    public class UserLoginDto
    {
        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }
}

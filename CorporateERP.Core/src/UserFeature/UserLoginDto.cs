using System.ComponentModel.DataAnnotations;

namespace CorporateERP.Core.src.UserFeature
{
    public class UserLoginDto
    {
        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        //public UserEntity User { get; set; }
    }
}

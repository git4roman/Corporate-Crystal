using System.ComponentModel.DataAnnotations;

namespace CorporateERP.Areas.Admin.Models.User
{
    public class UserUpdatePasswordViewModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage ="New Password required")]
        public string NewPassword { get; set; }
    }
}

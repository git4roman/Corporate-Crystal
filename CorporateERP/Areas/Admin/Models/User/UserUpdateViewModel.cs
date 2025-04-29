using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CorporateERP.Areas.Admin.Models.User
{
    public class UserUpdateViewModel: UserCreateViewModel
    {
        [ValidateNever]
        public new string Password { get; set; }
        public int Id { get; set; }
    }
}

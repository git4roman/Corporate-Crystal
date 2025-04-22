using System.ComponentModel.DataAnnotations;

namespace CorporateERP.DTOs
{
    // DTOs/UserRegistrationDto.cs
    public class UserDto
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty; // plain password for registration
        //[Required]
        public int RoleId {  get; set; } 
        public int CompanyId {  get; set; } 
        public int BranchId {  get; set; }
    }

}

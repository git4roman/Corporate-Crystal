using System.ComponentModel.DataAnnotations;

namespace CorporateERP.Areas.Admin.Models.CompanyGroup
{
    public class CompanyGroupCreateViewModel
    {
        [Required(ErrorMessage = "Company Group Name is required.")]
        [MinLength(6, ErrorMessage = "Name must be at least 6 characters long.")]
        [RegularExpression(@"^[^\d]*$", ErrorMessage = "Name must not contain numbers.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Location is required.")]
        public string Location { get; set; }


        

    }
}

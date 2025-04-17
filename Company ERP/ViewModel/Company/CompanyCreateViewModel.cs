using System.ComponentModel.DataAnnotations;
using Company_ERP.ViewModel.CompanyGroup;

namespace Company_ERP.ViewModel.Company
{
    public class CompanyCreateViewModel
    {
        [Required(ErrorMessage = "Company Name is required.")]
        [MinLength(6, ErrorMessage = "Name must be at least 6 characters long.")]
        [RegularExpression(@"^[^\d]*$", ErrorMessage = "Name must not contain numbers.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Location is required.")]
        public string Location { get; set; }
        [Required(ErrorMessage = "Please select a Company Group.")]
        public int? CompanyGroupId { get; set; }
        public ICollection<CompanyGroupViewModel> CompanyGroups { get; set; } = new List<CompanyGroupViewModel>();

    }
}

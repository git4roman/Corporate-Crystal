using System.ComponentModel.DataAnnotations;

namespace Company_ERP.ViewModel.CompanyGroup
{
    public class CompanyGroupCreateViewModel
    {
        [Required(ErrorMessage ="Please insert a name for your Company Group")]
        public string Name { get; set; }
        public string Location { get; set; }

    }
}

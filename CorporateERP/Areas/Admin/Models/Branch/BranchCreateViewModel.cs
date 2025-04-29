using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CorporateERP.Areas.Admin.Models.Branch
{
    public class BranchCreateViewModel
    {
        public string Name { get; set; }
        public string Location { get; set; }
        public int CompanyId { get; set; }
        [ValidateNever]
        public SelectList Companies { get; set; } 
    }
}

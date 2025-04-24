using System.Globalization;
using CorporateERP.Core.src.Entities;
namespace CorporateERP.ViewModel.CompanyGroup
{
    public class CompanyGroupViewModel: CompanyGroupUpdateViewModel
    {        
        public int Id { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
    }
}

namespace Company_ERP.ViewModel.CompanyGroup
{
    public class CompanyGroupIndexCreateViewModel
    {
        public List<CompanyGroup> CompanyGroups { get; set; } = new List<CompanyGroup>();
        public CompanyGroupCreateViewModel NewCompanyGroup { get; set; } = new CompanyGroupCreateViewModel();

    }
}

using Company_ERP.Models;
using Company_ERP.ViewModel.CompanyGroup;

namespace Company_ERP.Services.IServices
{
    public interface ICompanyGroupService
    {
        IEnumerable<CompanyGroup> GetAll();
        CompanyGroup Get(int id);
        void Add(CompanyGroupCreateViewModel companyGroupCreate);
        void Delete(int id);
        void Update(CompanyGroupUpdateViewModel companyGroupUpdate);
        void SaveChanges();
    }
}

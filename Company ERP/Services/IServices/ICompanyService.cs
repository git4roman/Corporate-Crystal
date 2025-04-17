using Company_ERP.Models;
using Company_ERP.ViewModel.Company;

namespace Company_ERP.Services.IServices
{
    public interface ICompanyService
    {
        void Add(CompanyCreateViewModel company);
        void Delete(int id);
        void Update(CompanyUpdateViewModel company);
        void SaveChanges();
    }
}

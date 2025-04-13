using Company_ERP.Models;

namespace Company_ERP.Services.IServices
{
    public interface ICompanyService
    {
        IEnumerable<Company> GetAll(int id);
        Company Get(int id);
        void Add(Company company);
        void Delete(int id);
        void Update(Company company);
        void SaveChanges();
    }
}

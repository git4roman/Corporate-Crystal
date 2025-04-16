using Company_ERP.Models;

namespace Company_ERP.Services.IServices
{
    public interface ICompanyGroupService
    {
        IEnumerable<CompanyGroup> GetAll();
        CompanyGroup Get(int id);
        void Add(CompanyGroup cgroup);
        void Delete(int id);
        void Update(CompanyGroup cGroup);
        void SaveChanges();
    }
}

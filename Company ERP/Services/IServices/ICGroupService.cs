using Company_ERP.Models;

namespace Company_ERP.Services.IServices
{
    public interface ICGroupService
    {
        IEnumerable<CGroup> GetAll();
        CGroup Get(int id);
        void Add(CGroup cgroup);
        void Delete(int id);
        void Update(CGroup cGroup);
        void SaveChanges();
    }
}

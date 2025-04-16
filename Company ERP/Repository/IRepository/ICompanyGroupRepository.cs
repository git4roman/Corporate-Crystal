using Company_ERP.Models;

namespace Company_ERP.Repository.IRepository
{
    public interface ICompanyGroupRepository: IRepository<CompanyGroup>
    {
        void Update(CompanyGroup cGroup);
    }
}

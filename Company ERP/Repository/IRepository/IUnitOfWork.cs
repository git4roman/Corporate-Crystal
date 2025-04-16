using Company_ERP.Data;

namespace Company_ERP.Repository.IRepository
{
    public interface IUnitOfWork
    {
       ICompanyGroupRepository CompanyGroup { get; }
        ICompanyRepository Company { get; }
        void Save();

    }
}

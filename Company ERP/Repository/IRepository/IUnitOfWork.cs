using Company_ERP.Data;

namespace Company_ERP.Repository.IRepository
{
    public interface IUnitOfWork
    {
       ICGroupRepository CGroup { get; }
        ICompanyRepository Company { get; }
        void Save();

    }
}

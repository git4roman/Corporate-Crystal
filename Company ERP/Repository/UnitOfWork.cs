using Company_ERP.Data;
using Company_ERP.Repository.IRepository;
namespace Company_ERP.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private AppDbContext _db;
        public ICompanyGroupRepository CompanyGroup { get; private set; }
        public ICompanyRepository Company { get; private set; }
        public UnitOfWork(AppDbContext db)
        {
            _db = db;
            CompanyGroup = new CompanyGroupRepository(_db);
            Company= new CompanyRepository(_db);
        }

        public void Save()
        {
            _db.SaveChanges();
        }

    }
}

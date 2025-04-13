using Company_ERP.Data;
using Company_ERP.Repository.IRepository;
namespace Company_ERP.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private AppDbContext _db;
        public ICGroupRepository CGroup { get; private set; }
        public ICompanyRepository Company { get; private set; }
        public UnitOfWork(AppDbContext db)
        {
            _db = db;
            CGroup = new CGroupRepository(_db);
            Company= new CompanyRepository(_db);
        }

        public void Save()
        {
            _db.SaveChanges();
        }

    }
}

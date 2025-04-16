using Company_ERP.Data;
using Company_ERP.Models;
using Company_ERP.Repository.IRepository;

namespace Company_ERP.Repository
{
    public class CompanyGroupRepository : Repository<CompanyGroup>, ICompanyGroupRepository
    {
        private readonly AppDbContext _context;
        public CompanyGroupRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public void Update(CompanyGroup cGroup)
        {
            _context.Update(cGroup);
        }
    }
}

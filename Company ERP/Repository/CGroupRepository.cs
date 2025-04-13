using Company_ERP.Data;
using Company_ERP.Models;
using Company_ERP.Repository.IRepository;

namespace Company_ERP.Repository
{
    public class CGroupRepository : Repository<CGroup>, ICGroupRepository
    {
        private readonly AppDbContext _context;
        public CGroupRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public void Update(CGroup cGroup)
        {
            _context.Update(cGroup);
        }
    }
}

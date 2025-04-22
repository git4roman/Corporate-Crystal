using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorporateERP.Core.src.BranchFeature
{
    public interface IBranchRepository
    {
        Task<ICollection<BranchEntity>> GetAll();
        Task<BranchEntity> GetById(int id);
        Task Add(BranchEntity entity);
        Task Update(BranchEntity entity);
        Task Delete(BranchEntity entity);
    }
}

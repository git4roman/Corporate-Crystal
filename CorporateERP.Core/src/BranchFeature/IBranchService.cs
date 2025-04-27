using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CorporateERP.Core.src.BranchFeature;

namespace CorporateERP.Core.src.BranchFeature
{
    public interface IBranchService
    {
        Task<ICollection<BranchEntity>> GetAll();
        Task<BranchEntity> GetById(int id);
        Task Add(BranchCreateDto dto);
        Task Update(BranchUpdateDto dto);
        Task Delete(int id);
    }
}

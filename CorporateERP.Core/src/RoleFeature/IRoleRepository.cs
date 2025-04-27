using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorporateERP.Core.src.RoleFeature
{
    public interface IRoleRepository
    {
        Task<ICollection<RoleEntity>> GetAll();
        Task Add(RoleEntity entity);
        Task Update(RoleEntity entity);
        Task<RoleEntity> GetById(int id);
        Task Delete(RoleEntity entity);
    }
}

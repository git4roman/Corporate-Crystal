using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorporateERP.Core.src.RoleFeature
{
    public interface IRoleService
    {
        Task<ICollection<RoleEntity>> GetAll();
        Task Add(RoleCreateDto dto);
        Task Update(RoleUpdateDto dto);
        Task Delete(RoleEntity entity);


    }
}

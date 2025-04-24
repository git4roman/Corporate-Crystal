using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorporateERP.Core.src.CompanyGroupFeature
{
    public interface ICompanyGroupService
    {
        Task<ICollection<CompanyGroupEntity>> GetAll();
        Task Add(CompanyGroupCreateDto dto);
        Task Update(CompanyGroupUpdateDto dto);
        Task Delete(CompanyGroupEntity entity);

        Task Activate(int id);
        Task Deactivate(int id);

    }
}

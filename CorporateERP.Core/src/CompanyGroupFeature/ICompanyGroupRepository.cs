using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorporateERP.Core.src.CompanyGroupFeature
{
    public interface ICompanyGroupRepository
    {
        Task<ICollection<CompanyGroupEntity>> GetAll();
        Task Add(CompanyGroupEntity entity);
        Task Update(CompanyGroupEntity entity);
        Task<CompanyGroupEntity> GetById(int id);
        Task Delete(CompanyGroupEntity entity);
    }
}

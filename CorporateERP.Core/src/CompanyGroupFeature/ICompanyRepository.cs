using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CorporateERP.Core.src.Dto.Company;
using CorporateERP.Core.src.Entities;

namespace CorporateERP.Core.src.CompanyGroupFeature
{
    public interface ICompanyRepository
    {
        Task<ICollection<CompanyEntity>> GetAll();
        Task<CompanyEntity> GetById(int id);
        Task Add(CompanyEntity entity);
        Task Update(CompanyEntity entity);
        Task Delete(CompanyEntity entity);
    }
}

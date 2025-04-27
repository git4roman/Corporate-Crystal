using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CorporateERP.Core.src.CompanyFeature;

namespace CorporateERP.Core.src.CompanyFeature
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

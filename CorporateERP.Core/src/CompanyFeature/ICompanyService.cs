using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorporateERP.Core.src.CompanyFeature
{
    public interface ICompanyService
    {
        Task<ICollection<CompanyEntity>> GetAll();
        Task<CompanyEntity> GetById(int id);
        Task Add(CompanyCreateDto dto);
        Task Update(CompanyUpdateDto dto);
        Task Delete(int id);
    }
}

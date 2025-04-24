using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CorporateERP.Core.src.Dto.Company;
using CorporateERP.Core.src.Entities;

namespace CorporateERP.Core.src.Interfaces.Repositories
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

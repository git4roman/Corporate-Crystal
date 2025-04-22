using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Erp.Core.CompanyGroupFeature;
using Erp.Core.src;
using Erp.Core.src.CompanyGroupFeature;

namespace Erp.Core.CompanyGroupFeature
{
    public class CoreCompanyGroupService
    {
        private readonly CompanyGroupRepositoryInterface _companyGroupRepository;
        private readonly UowInferface _uow;

        public CoreCompanyGroupService(
            CompanyGroupRepositoryInterface x,
            UowInferface uow
            ) {
            _companyGroupRepository = x;
            _uow = uow;
        }

        public void Create(CompanyGroupCreateDto dto)
        {
            var e = new CompanyGroupEntity(dto.Name,dto.Location);
            _companyGroupRepository.Insert(e);
            _uow.SaveChanges();          
        }
        public void Update(string name, string location)
        {

        }
    }
}

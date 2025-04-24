using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorporateERP.Core.src.CompanyGroupFeature
{
    public class CompanyGroupService : ICompanyGroupService
    {
        private ICompanyGroupRepository _companyGroupRepository;
        public CompanyGroupService(ICompanyGroupRepository x)
        {
             _companyGroupRepository=x;

        }

        public async Task Add(CompanyGroupCreateDto dto)
        {
            var entity = new CompanyGroupEntity(dto.Name, dto.Location);
           await _companyGroupRepository.Add(entity);
            
        }
        public async Task Update(CompanyGroupUpdateDto dto)
        {

            var existing = await _companyGroupRepository.GetById(dto.Id);
            if (existing == null) { throw new Exception($"Company group with {dto.Id} not found"); }
            existing.Name= dto.Name;
            existing.Location= dto.Location;
            await _companyGroupRepository.Update(existing);
        }

        public async Task Delete (CompanyGroupEntity entity)
        {
            var existing = await _companyGroupRepository.GetById(entity.Id);
            if (existing == null) { throw new Exception($"Company group with {entity.Id} not found"); }
            await _companyGroupRepository.Delete(existing);

        }

        public async Task Activate(int id)
        {
            var companyGroup = await _companyGroupRepository.GetById(id) ?? throw new CompanyGroupNotFoundException(id);
            companyGroup.Activate();
            _companyGroupRepository.Update(companyGroup);
            // save changes asyc
        }

        public async Task Deactivate(int id)
        {
            var companyGroup = await _companyGroupRepository.GetById(id) ?? throw new CompanyGroupNotFoundException(id);
            companyGroup.Deactivate();
            _companyGroupRepository.Update(companyGroup);
            // save cahgens asyc
        }

        public async Task<ICollection<CompanyGroupEntity>> GetAll()
        {
            return await _companyGroupRepository.GetAll();
        }


    }
}

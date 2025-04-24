using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CorporateERP.Core.src.CompanyGroupFeature;
using CorporateERP.Core.src.Dto.Company;
using CorporateERP.Core.src.Entities;
using CorporateERP.Core.src.Interfaces.Repositories;
using CorporateERP.Core.src.ViewModel.CompanyGroup;

namespace CorporateERP.Core.src.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly ICompanyRepository _companyRepository;
        public CompanyService(ICompanyRepository x)
        {
            _companyRepository = x;
        }

        public async Task Add(CompanyCreateDto dto)
        {
            var entity = new CompanyEntity(dto.Name,dto.Location,dto.CompanyGroupId);
          await  _companyRepository.Add(entity);
        }

        public async Task Delete(int id)
        {
            var existing = await _companyRepository.GetById(id);
            if (existing == null) {
            throw new Exception("ma eta service bata");
            }
                await _companyRepository.Delete(existing);
        }

        public async Task<ICollection<CompanyEntity>> GetAll()
        {
           var entity = await _companyRepository.GetAll();
            return entity;
        }

        public async Task Update(CompanyUpdateDto dto)
        {
            var existing = await _companyRepository.GetById(dto.Id);
            if (existing == null)
            {
                throw new Exception($"Company With Id:{dto.Id} not found");
            }
            existing.Name = dto.Name;
            existing.Location = dto.Location;
            existing.CompanyGroupId = dto.CompanyGroupId;
            await _companyRepository.Update(existing);
        }
        public async Task<CompanyEntity> GetById(int id)
        {
            return await _companyRepository.GetById(id);
        }
    }
}

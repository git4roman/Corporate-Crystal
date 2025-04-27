using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorporateERP.Core.src.RoleFeature
{
    public class RoleService : IRoleService
    {
        private IRoleRepository _roleRepository;
        public RoleService(IRoleRepository x)
        {
             _roleRepository=x;
        }
        public async Task Add(RoleCreateDto dto)
        {
            var entity = new RoleEntity(dto.Name);
            await _roleRepository.Add(entity);            
        }
        public async Task Update(RoleUpdateDto dto)
        {
            var existing = await _roleRepository.GetById(dto.Id);
            if (existing == null) { throw new Exception($"Role with {dto.Id} not found"); }
            existing.Name= dto.Name;
            await _roleRepository.Update(existing);
        }
        public async Task Delete (RoleEntity entity)
        {
            var existing = await _roleRepository.GetById(entity.Id);
            if (existing == null) { throw new Exception($"Company group with {entity.Id} not found"); }
            await _roleRepository.Delete(existing);

        }        
        public async Task<ICollection<RoleEntity>> GetAll()
        {
            return await _roleRepository.GetAll();
        }


    }
}

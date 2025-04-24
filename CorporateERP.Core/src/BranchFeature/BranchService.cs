using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorporateERP.Core.src.BranchFeature
{
    public class BranchService : IBranchService
    {
        private readonly IBranchRepository _branchRepository;
        public BranchService(IBranchRepository x)
        {
            _branchRepository = x;
        }
        public async Task Add(BranchCreateDto dto)
        {
            var entity = new BranchEntity(dto.Name, dto.Location, dto.CompanyId);
            await _branchRepository.Add(entity);
        }

        public async Task Delete(int id)
        {

            var existing = await _branchRepository.GetById(id);
            if (existing == null) throw new Exception($"Branch With Id:{id} not found");
            await _branchRepository.Delete(existing);
        }

        public async Task<ICollection<BranchEntity>> GetAll()
        {
            var entity = await _branchRepository.GetAll();
            return entity;
        }

        public async Task<BranchEntity> GetById(int id)
        {
            return await _branchRepository.GetById(id);
        }

        public async Task Update(BranchUpdateDto dto)
        {
            var existing = await _branchRepository.GetById(dto.Id);
            if(existing==null) throw new Exception($"Branch With Id:{dto.Id} not found");
            existing.Name = dto.Name;
            existing.Location = dto.Location;
            existing.CompanyId = dto.CompanyId;
            await _branchRepository.Update(existing);
        }
    }
}

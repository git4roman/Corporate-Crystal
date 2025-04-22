using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CorporateERP.Core.src.BranchFeature;
using CorporateERP.DataAccess.Data;
using Microsoft.EntityFrameworkCore;

namespace CorporateERP.DataAccess.Repositories
{
    public class BranchRepository:IBranchRepository
    {
        private readonly AppDbContext _appDbContext;
        public BranchRepository(AppDbContext x)
        {
            _appDbContext = x;
        }

        public async Task Add(BranchEntity entity)
        {
            _appDbContext.Branches.Add(entity);
            await _appDbContext.SaveChangesAsync();
        }

        public async Task Delete(BranchEntity entity)
        {
            _appDbContext.Branches.Remove(entity);
            await _appDbContext.SaveChangesAsync();
        }
        public async Task<BranchEntity> GetById(int id)
        {
            var existing = await _appDbContext.Branches.FindAsync(id);
            if (existing != null)
            {
                return existing;
            }
            throw new Exception("Ma repo bata");
        }

        public async Task<ICollection<BranchEntity>> GetAll()
        {
            var entity = await _appDbContext.Branches.Include(b=>b.Company).ToListAsync();
            return entity;
        }

        public async Task Update(BranchEntity entity)
        {
            _appDbContext.Update(entity);
            await _appDbContext.SaveChangesAsync();
        }
    }
}

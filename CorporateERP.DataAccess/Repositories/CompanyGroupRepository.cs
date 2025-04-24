using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CorporateERP.Core.src.CompanyGroupFeature;
using CorporateERP.DataAccess.Data;
using Microsoft.EntityFrameworkCore;

namespace CorporateERP.DataAccess.Repositories
{
    public class CompanyGroupRepository : ICompanyGroupRepository
    { 
        private readonly AppDbContext _appDbContext;
        public CompanyGroupRepository(AppDbContext x) {
            _appDbContext = x;
        }
        public async Task Add(CompanyGroupEntity entity)
        {
            _appDbContext.CompanyGroups.Add(entity);
            await _appDbContext.SaveChangesAsync();
        }
        public async Task Update(CompanyGroupEntity entity)
        {
            _appDbContext.CompanyGroups.Update(entity);
            await _appDbContext.SaveChangesAsync();
        }
        public async Task<CompanyGroupEntity> GetById(int id)
        {
            return await _appDbContext.CompanyGroups.FindAsync(id);

        }

        public async Task Delete(CompanyGroupEntity entity)
        {
            _appDbContext.CompanyGroups.Remove(entity);
            await _appDbContext.SaveChangesAsync();
        }

        public async Task<ICollection<CompanyGroupEntity>> GetAll()
        {
            return await _appDbContext.CompanyGroups.ToListAsync();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CorporateERP.Core.src.RoleFeature;
using CorporateERP.DataAccess.Data;
using Microsoft.EntityFrameworkCore;

namespace CorporateERP.DataAccess.Repositories
{
    public class RoleRepository : IRoleRepository
    { 
        private readonly AppDbContext _appDbContext;
        public RoleRepository(AppDbContext x) {
            _appDbContext = x;
        }
        public async Task Add(RoleEntity entity)
        {
            _appDbContext.Roles.Add(entity);
            await _appDbContext.SaveChangesAsync();
        }
        public async Task Update(RoleEntity entity)
        {
            _appDbContext.Roles.Update(entity);
            await _appDbContext.SaveChangesAsync();
        }
        public async Task<RoleEntity> GetById(int id)
        {
            return await _appDbContext.Roles.FindAsync(id);

        }

        public async Task Delete(RoleEntity entity)
        {
            _appDbContext.Roles.Remove(entity);
            await _appDbContext.SaveChangesAsync();
        }

        public async Task<ICollection<RoleEntity>> GetAll()
        {
            return await _appDbContext.Roles.ToListAsync();
        }
    }
}

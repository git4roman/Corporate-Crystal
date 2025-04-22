using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CorporateERP.Core.src.CompanyGroupFeature;
using CorporateERP.Core.src.Entities;
using CorporateERP.DataAccess.Data;
using Microsoft.EntityFrameworkCore;

namespace CorporateERP.DataAccess.Repositories
{
    public class CompanyRepository : ICompanyRepository
    {
        private readonly AppDbContext _appDbContext;
        public CompanyRepository(AppDbContext x)
        {
            _appDbContext = x;
        }

        public async Task Add(CompanyEntity entity)
        {
            _appDbContext.Companies.Add(entity);
            await _appDbContext.SaveChangesAsync();
        }

        public async Task Delete(CompanyEntity entity)
        {
            _appDbContext.Companies.Remove(entity);
            await _appDbContext.SaveChangesAsync();
        }
        public async Task<CompanyEntity> GetById(int id)
        {
            var existing = await _appDbContext.Companies.FindAsync(id);
            if (existing != null)
            {
                return existing;
            }
            throw new Exception("Ma repo bata");
        }

        public async Task<ICollection<CompanyEntity>> GetAll()
        {
            var entity= await _appDbContext.Companies.Include(c=>c.CompanyGroup).ToListAsync();
            return entity;
        }

        public async Task Update(CompanyEntity entity)
        {
          _appDbContext.Update(entity);
            await _appDbContext.SaveChangesAsync();
        }
    }
}

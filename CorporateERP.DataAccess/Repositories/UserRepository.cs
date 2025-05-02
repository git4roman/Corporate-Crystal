using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CorporateERP.Core.src.UserFeature;
using CorporateERP.DataAccess.Data;
using Microsoft.EntityFrameworkCore;

namespace CorporateERP.DataAccess.Repositories
{
    public class UserRepository: IUserRepository
    {
        
        private readonly AppDbContext _appDbContext;
        public UserRepository(AppDbContext appDbContext) {
            _appDbContext = appDbContext;
        }

        public async Task<ICollection<UserEntity>> GetAll()
        {
            return await _appDbContext.Users.ToListAsync();
        }

        public async Task<UserEntity> GetById(int id)
        {
            var entity = await _appDbContext.Users.FindAsync(id);
            if (entity == null) { throw new Exception($"No User with id: {id} found"); }
            return entity;
        }

        public async Task Add(UserEntity entity)
        {
            _appDbContext.Users.Add(entity);
            await _appDbContext.SaveChangesAsync();
        }

        public async Task Delete(UserEntity entity)
        {
             _appDbContext.Users.Remove(entity);
            await _appDbContext.SaveChangesAsync();

        }      

        public async Task Update(UserEntity entity)
        {
             _appDbContext.Update(entity);
            await _appDbContext.SaveChangesAsync();
        }

        public async Task<UserEntity> GetByEmail(string Email)
        {
            var user = await _appDbContext.Users.Include(u=>u.Role).FirstOrDefaultAsync(u=>u.Email == Email);
            return user;
        }

        
    }
}

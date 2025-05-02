using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CorporateERP.Core.src.UserFeature;

namespace CorporateERP.Core.src.UserFeature
{
    public interface IUserRepository
    {
        Task<ICollection<UserEntity>> GetAll();
        Task Add(UserEntity entity);
        Task Update(UserEntity entity);
        Task<UserEntity> GetById(int id);
        Task Delete(UserEntity entity);
        Task<UserEntity> GetByEmail(string email);
    }
}

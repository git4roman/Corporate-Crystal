using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CorporateERP.Core.src.UserFeature;

namespace CorporateERP.Core.src.UserFeature
{
    public interface IUserService
    {
        Task Add(UserCreateDto dto);
        Task Update(UserUpdateDto dto);
        Task Delete(int id);
        Task UpdatePassword(UserUpdatePasswordDto dto);
        Task<UserEntity> ValidateUserAsync(UserLoginDto dto);
    }
}

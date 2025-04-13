using Company_ERP.DTOs;
using Company_ERP.Models;

namespace Company_ERP.Services.IServices
{
    public interface IUserService
    {
        //Task<User> CreateUserAsync(UserLoginDto user);
        Task<User>? CreateUserAsync(UserDto userDto);
        Task<User> LoginUser(UserLoginDto userDto);
        Task<IEnumerable<User>> GetAllUsersAsync();
    }
}

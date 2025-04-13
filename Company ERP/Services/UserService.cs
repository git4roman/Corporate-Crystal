using Company_ERP.Controllers;
using Company_ERP.Data;
using Company_ERP.DTOs;
using Company_ERP.Models;
using Company_ERP.Services.IServices;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Company_ERP.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly ILogger<UserService> _logger;

        public UserService(AppDbContext context, IPasswordHasher<User> passwordHasher, ILogger<UserService> logger)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _logger = logger;
        }

        
        public async Task<User> CreateUserAsync(UserDto userDto)
        {
            var user = new User
            {
                Email = userDto.Email,
                Address = userDto.Address,
                PhoneNumber = userDto.PhoneNumber,
                Username = userDto.Username,
                BranchId = userDto.BranchId

            };

            user.PasswordHash = _passwordHasher.HashPassword(user, userDto.Password);

            _context.Users.Add(user);
            return user;

        }
        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await _context.Users.ToListAsync();
        }


        public async Task<User> LoginUser(UserLoginDto userDto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userDto.Email);

            if (user == null)
            {
                return null;
            }

            var isPasswordValid = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, userDto.Password);

            Console.WriteLine($"Password valid: {isPasswordValid}");

            if (isPasswordValid == PasswordVerificationResult.Success)
            {
                return user;
            }

            return null;
        }



    }
}

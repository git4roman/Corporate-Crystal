using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CorporateERP.Core.src.CompanyFeature;
using CorporateERP.Core.src.CompanyGroupFeature;
using CorporateERP.Core.src.UserFeature;
using Microsoft.AspNetCore.Identity;
namespace CorporateERP.Core.src.UserFeature
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher<UserEntity> _passwordHasher;
        public UserService(IUserRepository x, IPasswordHasher<UserEntity> y)
        {
            _userRepository = x;
            _passwordHasher = y;
        }

        public async Task Add(UserCreateDto dto)
        {
            var entity = new UserEntity(firstName: dto.FirstName,
        lastName: dto.LastName,
        email: dto.Email,
        username: dto.Username,
        role: dto.Role,
        location: dto.Location,
        phoneNumber: dto.PhoneNumber,
        gender: dto.Gender);
            entity.PasswordHash = _passwordHasher.HashPassword(entity, dto.Password);
            await _userRepository.Add(entity);
        }

        public async Task Delete(int id)
        {
            var existing = await _userRepository.GetById(id);
            if (existing == null)
            {
                throw new Exception("ma eta service bata");
            }
            await _userRepository.Delete(existing);
        }

        public Task<ICollection<UserEntity>> GetAll()
        {
            throw new NotImplementedException();
        }

        public async Task Update(UserUpdateDto dto)
        {
            var entity = await _userRepository.GetById(dto.Id);
            if (entity == null) { throw new Exception($"User with {dto.Id} not found"); }
            entity.FirstName = dto.FirstName;
            entity.LastName = dto.LastName;
            entity.Email = dto.Email;
            entity.Username = dto.Username;
            entity.Role = dto.Role;
            entity.Location = dto.Location;
            entity.PhoneNumber = dto.PhoneNumber;
            entity.Gender = dto.Gender;
            await _userRepository.Update(entity);
        }

        public async Task UpdatePassword(UserUpdatePasswordDto dto)
        {
            var entity = await _userRepository.GetById(dto.Id);
            if (entity == null) { throw new Exception($"No User found with id {dto.Id}"); }
            entity.PasswordHash = _passwordHasher.HashPassword(entity, dto.NewPassword);
            await _userRepository.Update(entity);
        }

        public async Task<UserEntity> ValidateUserAsync(UserLoginDto dto)
        {
            var user = await _userRepository.GetByEmail(dto.Email);
            if (user == null)
            {
                throw new Exception($"The user with {dto.Email} doesnt exist");
            }
            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
            if (result == PasswordVerificationResult.Failed)
            {
                throw new Exception("Invalid credentials.");
            }
            return user;

        }

    }
}

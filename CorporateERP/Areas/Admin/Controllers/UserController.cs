using System.Threading.Tasks;
using CorporateERP.Core.src.UserFeature;
using CorporateERP.DataAccess.Data;
using CorporateERP.Areas.Admin.Models.User;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace CorporateERP.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly IUserService _userService;
        private readonly AppDbContext _appDbContext;

        public UserController(IUserService userService, AppDbContext appDbContext)
        {
            _userService = userService;
            _appDbContext = appDbContext; 
        }
            
        public async Task<IActionResult> Index()
        {
            var entityList = await _appDbContext.Users.Include(u => u.Role).ToListAsync();
            var vm = entityList.Select(u => new UserViewModel
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName    = u.LastName,
                Email = u.Email,
                Gender = u.Gender,
                RoleName= u.Role.Name,
                Location= u.Location,
                Username=u.Username
            }).ToList();
            return View(vm);
        }
        [HttpGet]
        public async Task<ActionResult> Create()
        {
            var roles = await _appDbContext.Roles.ToListAsync();
            if (roles != null)
            {
                var vm = new UserCreateViewModel
                {
                    Roles = new SelectList(roles, "Id", "Name")
                };
                return View(vm);
            }
            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> Create(UserCreateViewModel vm)
        {
            if(!ModelState.IsValid)
            {
                return RedirectToAction("Create");
            }
            var role = await _appDbContext.Roles.FindAsync(vm.RoleId);
            if (role != null) {
                var dto = new UserCreateDto
                {
                    Email = vm.Email,
                    FirstName = vm.FirstName,
                    LastName = vm.LastName,
                    Password = vm.Password,
                    Location = vm.Location,
                    PhoneNumber = vm.PhoneNumber,
                    Gender = vm.Gender,
                    Username = vm.Username,
                    Role = role
                };
            await _userService.Add(dto);
            return RedirectToAction("Index");
            }
            throw new Exception("Role not found");
        }

        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _userService.Delete(id);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
            


        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            var existing= await _appDbContext.Users.FirstOrDefaultAsync(u => u.Id == id);
            if (existing == null) { return RedirectToAction("Index"); }
            var roles = await _appDbContext.Roles.ToListAsync();
            var vm = new UserUpdateViewModel
            {
                Email = existing.Email,
                FirstName = existing.FirstName,
                LastName = existing.LastName,
                Location = existing.Location,
                PhoneNumber = existing.PhoneNumber,
                Gender = existing.Gender,
                Username = existing.Username,
                RoleId = existing.RoleId,
                Id = existing.Id,
                Roles = new SelectList(roles, "Id", "Name")
            };
            return View(vm);
        }


        [HttpPost]
        public async Task<IActionResult> Update(UserUpdateViewModel vm)
        {
            var role = await _appDbContext.Roles.FindAsync(vm.RoleId);
            if (role != null)
            {
                var dto = new UserUpdateDto
                {
                    Id = vm.Id,
                    FirstName = vm.FirstName,
                    LastName = vm.LastName,
                    Location = vm.Location,
                    PhoneNumber = vm.PhoneNumber,
                    Gender = vm.Gender,
                    Username = vm.Username,
                    Role= role,
                    RoleId= vm.RoleId,
                    Email = vm.Email
                };
                await _userService.Update(dto);
                return RedirectToAction("Index");
            }
            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> UpdateUserPassword(int id)
        {
            var user = await _appDbContext.Users.FindAsync(id);
            var vm = new UserUpdatePasswordViewModel
            {
                Id = id,
                NewPassword=string.Empty
            };
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateUserPassword(UserUpdatePasswordViewModel vm)
        {
            if (vm.NewPassword == null) { 
                return RedirectToAction("UpdateUserPassword"); 
            }
            var dto = new UserUpdatePasswordDto
            {
                Id= vm.Id,
                NewPassword=vm.NewPassword,
            };
            await _userService.UpdatePassword(dto);
            return RedirectToAction("Index");
        }

        

        
    }
}
 
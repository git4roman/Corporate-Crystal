using System.Diagnostics;
using CorporateERP.Core.src.CompanyGroupFeature;
using CorporateERP.Core.src.RoleFeature;
using CorporateERP.DataAccess.Data;
using CorporateERP.Models;
using CorporateERP.Areas.Admin.Models.Role;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace CorporateERP.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]

    public class RoleController : Controller
    {
        private readonly IRoleService _roleService;
        private readonly AppDbContext _appDbContext;
        public RoleController(IRoleService roleService, AppDbContext x)
        {
            _roleService = roleService;
            _appDbContext = x;
        }

        public async Task<IActionResult> Index()
        {
            var roles = await _appDbContext.Roles.ToListAsync();
            var vm = roles.Select(r => new RoleViewModel
            {
                Id = r.Id,
                Name = r.Name,
            }).ToList();            
            return View(vm);
        }

        public IActionResult Create()
        {

            return View();
        }
        [HttpPost]

        public async Task<IActionResult> Create(RoleCreateViewModel vm)
        {
            if (ModelState.IsValid)
            {
                Console.WriteLine($"your company group name is : {vm.Name}");
                bool exists = _appDbContext.Roles.Any(cg => cg.Name.ToLower() == vm.Name.Trim().ToLower());
                if (exists)
                {
                    ModelState.AddModelError("Name", "A Role with this name already exists.");
                    return View(vm);
                }
                var dto = new RoleCreateDto
                {
                    Name = vm.Name
                };
                await _roleService.Add(dto);
                return RedirectToAction("Index");
            }
            return View(vm);
           
            
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var role = _appDbContext.Roles.Find(id);
            if (role == null)
            {
                var errorModel = new ErrorViewModel
                {
                    Title = "Role Not Found",
                    Message = $"No Role found with ID = {id}",
                    RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier,
                    ReturnUrl = "/Admin/roles"
                };

                return View("Error", errorModel);
            }
            await _roleService.Delete(role);
            TempData["Success"] = "Role deleted successfully!";

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Update(int id)
        {
            var role = _appDbContext.Roles.FirstOrDefault(cg => cg.Id == id);
            if (role == null)
            {
                var errorModel = new ErrorViewModel
                {
                    Title = "Role Not Found",
                    Message = $"No role found with ID = {id}",
                    RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier,
                    ReturnUrl = "/role"
                };
                return View("Error", errorModel);
            }

            var roleedit = new RoleUpdateViewModel
            {
                Id = role.Id,
                Name = role.Name,
            };
            return View(roleedit);
        }

        [HttpPost]
        public async Task<IActionResult> Update(RoleUpdateViewModel vm)
        {
            if (!ModelState.IsValid)
            {

                return View(vm);
            }
            var dto = new RoleUpdateDto
            {
                Id = vm.Id,
                Name = vm.Name,
            };
            await _roleService.Update(dto);
            return RedirectToAction("Index");
        }
    }
}

using CorporateERP.Core.src.CompanyFeature;
using CorporateERP.Core.src.CompanyGroupFeature;
using CorporateERP.DataAccess.Data;
using CorporateERP.Areas.Admin.Models.Company;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace CorporateERP.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]

    public class CompanyController : Controller
    {
        private readonly ICompanyService _companyService;
        private readonly ICompanyGroupService _companyGroupService;
        private readonly AppDbContext _appDbContext;
        public CompanyController(ICompanyService x, ICompanyGroupService companyGroupService,AppDbContext z)
        {
            _companyService = x;
            _companyGroupService = companyGroupService;
            _appDbContext = z;
        }
        public async Task<IActionResult> Index()
        {
            var entityList =await _companyService.GetAll();
            var vm = entityList.Select(c => new CompanyViewModel
            {
                Id = c.Id,
                Name = c.Name,
                Location = c.Location,
                CompanyGroupName= c.CompanyGroup.Name
            }).ToList();

            return View(vm);
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var entityList = await _appDbContext.CompanyGroups.ToListAsync();
            var vm = new CompanyCreateViewModel
            {
                CompanyGroups = new SelectList(entityList, "Id", "Name")
            };
            return View(vm);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(CompanyCreateViewModel vm)
        {
            if (!ModelState.IsValid) { return View(); }
            bool exists = _appDbContext.Companies.Any(c => c.Name.ToLower() == vm.Name.Trim().ToLower());
            if(exists)
            {
                ModelState.AddModelError("Name", "A company with the same name exists already");
                return View(vm);
            }
            var dto = new CompanyCreateDto
            {
                Name = vm.Name,
                Location = vm.Location,
                CompanyGroupId = vm.CompanyGroupId
            };
            await _companyService.Add(dto);
            return RedirectToAction("Index");
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            var existing = await _companyService.GetById(id);
            if (existing != null)
            {
                var allGroups = await _companyGroupService.GetAll(); 
                var vm = new CompanyUpdateViewModel
                {
                    Id = existing.Id,
                    Name = existing.Name,
                    Location = existing.Location,
                    CompanyGroupId = existing.CompanyGroupId,
                    CompanyGroups = new SelectList(allGroups, "Id", "Name")
                };
                return View(vm);
            }
            return NotFound(); // or redirect somewhere safe
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Update(CompanyUpdateViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                var allGroups = await _companyGroupService.GetAll();
                vm.CompanyGroups = new SelectList(allGroups, "Id", "Name");
                return View(vm);
            }

            var dto = new CompanyUpdateDto
            {
                Id = vm.Id,
                Name = vm.Name,
                Location = vm.Location,
                CompanyGroupId = vm.CompanyGroupId
            };

            await _companyService.Update(dto);
            TempData["ToastSuccess"] = "Company updated successfully!";
            return RedirectToAction("Index");
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _companyService.Delete(id);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}

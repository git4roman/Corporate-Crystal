using System.Diagnostics;
using CorporateERP.Core.src.CompanyGroupFeature;
using CorporateERP.DataAccess.Data;
using CorporateERP.Models;
using CorporateERP.Areas.Admin.Models.CompanyGroup;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace CorporateERP.Areas.Admin.Controllers
{
        [Area("Admin")]
    [Authorize]

    public class CompanyGroupController : Controller
    {

        //private readonly IUnitOfWork _unitOfWork;
        private readonly AppDbContext _dbContext;
        private readonly ICompanyGroupService _companyGroupService;
        public CompanyGroupController(AppDbContext dbContext, ICompanyGroupService x
            )
        {
            _companyGroupService = x;
            _dbContext = dbContext;
        }

        public async Task<IActionResult> Index()
        {
            var entityList = await _companyGroupService.GetAll();
            var vm = entityList.Select(c => new CompanyGroupViewModel
            {
                Id = c.Id,
                Name = c.Name,
                Location = c.Location
            }).ToList();
            return View(vm);
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var vm = new CompanyGroupCreateViewModel();
            return View(vm);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(CompanyGroupCreateViewModel vm)
        {
            if (ModelState.IsValid)
            {
                Console.WriteLine($"your company group name is : {vm.Name}");
                bool exists = _dbContext.CompanyGroups.Any(cg => cg.Name.ToLower() == vm.Name.Trim().ToLower());
                if (exists)
                {
                    ModelState.AddModelError("Name", "A Company Group with this name already exists.");
                    return View(vm); 
                }
                var dto = new CompanyGroupCreateDto
                {
                    Name = vm.Name,
                    Location = vm.Location
                };
                await _companyGroupService.Add(dto);
                TempData["Success"] = "Company Group created successfully!";
                return RedirectToAction("Index");
            }
            return View(vm);
        }


        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Update(int id)
        {
            var companygroup = _dbContext.CompanyGroups.FirstOrDefault(cg => cg.Id == id);
            if (companygroup == null)
            {
                var errorModel = new ErrorViewModel
                {
                    Title = "Company Group Not Found",
                    Message = $"No company group found with ID = {id}",
                    RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier,
                    ReturnUrl = "/companygroup"
                };
                return View("Error", errorModel);
            }

            var companygroupedit = new CompanyGroupUpdateViewModel
            {
                Id = companygroup.Id,
                Name = companygroup.Name,
                Location = companygroup.Location
            };
            return View(companygroupedit);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Update(CompanyGroupUpdateViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                
                return View(vm);
            }
            var dto = new CompanyGroupUpdateDto
            {
                Id = vm.Id,
                Name = vm.Name,
                Location = vm.Location
            };
           await _companyGroupService.Update(dto);
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var companygroup = _dbContext.CompanyGroups.Find(id);
            if (companygroup == null)
            {
                var errorModel = new ErrorViewModel
                {
                    Title = "Company Group Not Found",
                    Message = $"No company group found with ID = {id}",
                    RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier,
                    ReturnUrl = "/companygroup"
                };

                return View("Error", errorModel);
            }
            await _companyGroupService.Delete(companygroup);
            TempData["Success"] = "Company Group deleted successfully!";

            return RedirectToAction("Index");
        }

    }
}

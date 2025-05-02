using System.Threading.Tasks;
using CorporateERP.Core.src.BranchFeature;
using CorporateERP.DataAccess.Data;
using CorporateERP.Models;
using CorporateERP.Areas.Admin.Models.Branch;
using CorporateERP.Areas.Admin.Models.Company;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace CorporateERP.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]

    public class BranchController : Controller
    {
        private readonly IBranchService _branchService;
        private readonly AppDbContext _appDbContext;
        public BranchController(IBranchService x,AppDbContext y) {
            _branchService = x;
            _appDbContext = y;
        }

        [Authorize]
        public async Task<IActionResult> Index()
        {
            var entity = await _appDbContext.Branches.Include(b=>b.Company).ToListAsync();
            var vm = entity.Select(b => new BranchViewModel
            {
                Id = b.Id,
                Name = b.Name,
                Location = b.Location,
                CompanyName= b.Company.Name,
            } ).ToList();
            return View(vm);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var allCompanies = await _appDbContext.Companies.ToListAsync();
            var vm = new BranchCreateViewModel
            {
                Companies = new SelectList(allCompanies,"Id","Name")
            };

            return View(vm);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create (BranchCreateViewModel vm)
        {
            var dto = new BranchCreateDto
            {
                Name = vm.Name,
                Location = vm.Location,
                CompanyId = vm.CompanyId
            };
            await _branchService.Add(dto);
            return RedirectToAction("Index");
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            var entity= await _branchService.GetById(id);
            if (entity == null) throw new Exception();
            var allCompanies = await _appDbContext.Companies.ToListAsync();
            var vm = new BranchUpdateViewModel
            {
                Id = id,
                Name = entity.Name,
                Location = entity.Location,
                CompanyId = entity.CompanyId,
                Companies = new SelectList(allCompanies,"Id","Name")
            };
            //await _branchService.Update(vm);
            return View(vm);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Update(BranchUpdateViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                var allCompanies = await _appDbContext.Companies.ToListAsync();
                vm.Companies= new SelectList(allCompanies,"Id","Name");
                return View(vm); 
            }
            var dto = new BranchUpdateDto
            {
                Id = vm.Id,
                Name = vm.Name,
                Location = vm.Location,
                CompanyId = vm.CompanyId
            };
            await _branchService.Update(dto);
            TempData["ToastSuccess"] = "Branch updated successfully!";
            return RedirectToAction("Index");
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _branchService.Delete(id);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }

        }
    }
}

using Company_ERP.Data;
using Company_ERP.Repository.IRepository;
using Company_ERP.Services;
using Company_ERP.Services.IServices;
using Company_ERP.ViewModel.Company;
using Company_ERP.ViewModel.CompanyGroup;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Company_ERP.Controllers
{
    public class CompanyController : Controller
    {
        private readonly ICompanyService _companyService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly AppDbContext _dbContext;
        public CompanyController(ICompanyService companyService, IUnitOfWork unitOfWork, AppDbContext dbContext)
        {
            _companyService = companyService;
            _unitOfWork = unitOfWork;
            _dbContext = dbContext;
        }

        public ActionResult Index()
        {
            var companies = _dbContext.Companies.ToList();
            return View(companies);
        }
        public IActionResult Create()
        {
            var model = new CompanyCreateViewModel
            {
                CompanyGroups = _dbContext.CompanyGroups
                    .Select(cg=>new CompanyGroupViewModel {
                        Id = cg.Id,
                        Name = cg.Name}).ToList()
            };

            return View(model);
        }



        [HttpPost]
        public IActionResult Create(CompanyCreateViewModel companyCreate)
        {
            if (ModelState.IsValid)
            {
                bool exists = _dbContext.Companies
        .Any(cg => cg.Name.ToLower() == companyCreate.Name.Trim().ToLower());

                if (exists)
                {
                    ModelState.AddModelError("Name", "A Company with this name already exists.");
                    return View(companyCreate);
                }
                _companyService.Add(companyCreate);

                return RedirectToAction("Create");
            }
            else
            {

                return View(companyCreate);
            }
        }

        [HttpGet]
        public IActionResult Update(int id)
        {
            var company = _dbContext.Companies.FirstOrDefault(c => c.Id == id);
            var companyedit = new CompanyUpdateViewModel
            {
                Id = id,
                Name = company.Name,
                Location = company.Location,
                CompanyGroupId = company.CompanyGroupId,
            };
            return View(companyedit);
        }

        [HttpPost]
        public IActionResult Update(CompanyUpdateViewModel companyUpdate)
        {
            if (ModelState.IsValid)
            {
                _companyService.Update(companyUpdate);

            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            _companyService.Delete(id);
            return RedirectToAction("Index");
        }


    }
}

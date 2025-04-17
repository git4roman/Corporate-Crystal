using Company_ERP.Data;
using Company_ERP.Repository.IRepository;
using Company_ERP.Services.IServices;
using Company_ERP.ViewModel.CompanyGroup;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Company_ERP.Controllers
{
    public class CompanyGroupController : Controller
    {
        private readonly ICompanyGroupService _companyGroupService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly AppDbContext _dbContext;
        public CompanyGroupController(ICompanyGroupService companyGroupService,IUnitOfWork unitOfWork, AppDbContext dbContext
            )
        {
            _companyGroupService = companyGroupService;
            _unitOfWork = unitOfWork;
            _dbContext = dbContext;
        }

        public IActionResult Index()
        {
            var companyGroups = _dbContext.CompanyGroups.ToList();
            return View(companyGroups);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();  
        }
        

        [HttpPost]
        public IActionResult Create(CompanyGroupCreateViewModel companyGroupCreate)
        {
            if (ModelState.IsValid)
            {
                bool exists = _dbContext.CompanyGroups
        .Any(cg => cg.Name.ToLower() == companyGroupCreate.Name.Trim().ToLower());

                if (exists)
                {
                    ModelState.AddModelError("Name", "A Company Group with this name already exists.");
                    return View(companyGroupCreate); // Return view with error
                }
                _companyGroupService.Add(companyGroupCreate);
               
                return RedirectToAction("Create");
            }
            else
            {
                
                return View(companyGroupCreate);
            }
        }
        [HttpGet]

        public IActionResult Update(int id)
        {
            var companygroup = _dbContext.CompanyGroups.FirstOrDefault(cg => cg.Id == id);
            var companygroupedit = new CompanyGroupUpdateViewModel
            {
                Id= id,
                Name=companygroup.Name,
                Location=companygroup.Location
            };
            return View(companygroupedit);
        }

        [HttpPost]
        public IActionResult Update(CompanyGroupUpdateViewModel companyGroupUpdate)
        {
            if (ModelState.IsValid)
            {
            _companyGroupService.Update(companyGroupUpdate);

            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            _companyGroupService.Delete(id);
            //return Json(new { msg = $"Successfully deleted Item with id: {id}" });
            return RedirectToAction("Index");
        }

    }
}

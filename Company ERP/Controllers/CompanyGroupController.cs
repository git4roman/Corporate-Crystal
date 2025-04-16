using Company_ERP.Data;
using Company_ERP.Repository.IRepository;
using Company_ERP.Services.IServices;
using Company_ERP.ViewModel.CompanyGroup;
using Microsoft.AspNetCore.Mvc;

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
        

        [HttpPost]
        public IActionResult Create(CompanyGroupCreateViewModel companyGroupCreate)
        {
            _companyGroupService.Add(companyGroupCreate);
            return RedirectToAction("Index");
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
            _companyGroupService.Update(companyGroupUpdate);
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

using Company_ERP.Data;
using Company_ERP.Repository.IRepository;
using Company_ERP.Services.IServices;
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
    }
}

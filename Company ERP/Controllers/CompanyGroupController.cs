using Company_ERP.Repository.IRepository;
using Company_ERP.Services.IServices;
using Microsoft.AspNetCore.Mvc;

namespace Company_ERP.Controllers
{
    public class CompanyGroupController : Controller
    {
        private readonly ICompanyGroupService _companyGroupService;
        private readonly IUnitOfWork _unitOfWork;
        public CompanyGroupController(ICompanyGroupService companyGroupService,IUnitOfWork unitOfWork
            )
        {
            _companyGroupService = companyGroupService;
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            var cgroups = _unitOfWork.CompanyGroup.GetAll();
            return View(cgroups);
        }
    }
}

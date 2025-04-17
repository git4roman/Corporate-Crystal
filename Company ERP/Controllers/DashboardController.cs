using System.Text.RegularExpressions;
using Company_ERP.Models;
using Company_ERP.Services.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Company_ERP.Controllers
{
    public class DashboardController : Controller
    {
        // GET: CGroupController
        private readonly ICompanyGroupService _cGroupService;
        private readonly ICompanyService _companyService;
        public DashboardController(ICompanyGroupService cGroupService, ICompanyService companyService) {
            _cGroupService = cGroupService;
            _companyService = companyService;
        }
        public IActionResult Index()
        {
            return View();
            //return Json(cgroups);
        }


        public IActionResult GetAllCGroups()
        {
            var cgroups = _cGroupService.GetAll();
            return View(cgroups);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        //[HttpPost]
        //public IActionResult CreateCGroup(CompanyGroup cgroup)
        //{

        //    _cGroupService.Add(cgroup);
        //    _cGroupService.GetAll();
        //    _cGroupService.SaveChanges();
        //    //return Json(new { msg = "Successfully Created CGroup" });
        //    return RedirectToAction("GetAllCGroups");
        //}

        [HttpGet]
        public IActionResult DeleteCGroup(int id)
        {
            _cGroupService.Delete(id);
            //return Json(new { msg = $"Successfully deleted Item with id: {id}" });
            return RedirectToAction("GetAllCGroups");
        }

        [HttpGet]
        public IActionResult UpdateCGroup(int id)
        {
            var cGroup = _cGroupService.Get(id);
            return View(cGroup);
        }

        //[HttpPost]
        //public IActionResult UpdateCGroup(CompanyGroup cgroup)
        //{
        //    _cGroupService.Update(cgroup);
        //    //_cGroupService.SaveChanges();
        //    return RedirectToAction("GetAllCGroups");
        //}

        //[HttpPost]
        //public IActionResult Company(int Id)
        //{
        //    var companies= _companyService.GetAll(Id);
        //    ViewBag.cGroupId = Id;
        //    return View("IndexCompany", companies);
        //}
        
        [HttpPost]
        public IActionResult CompanyView([FromForm]int Id)
        {
            ViewBag.cGroupId = Id;
            return View("CreateCompany");
        }
        //[HttpPost]
        //public IActionResult CreateCompany([FromForm] Company company)
        //{
        //    _companyService.Add(company);
        //    ViewBag.cGroupId = company.CompanyGroupId;
        //    return View("GoBack");
        //    //return RedirectToAction("Company");
        //    //return Json(new { msg = "Success" });
        //}

        //[HttpGet]
        //public IActionResult CompanyDelete([FromRoute] int id)
        //{
        //    var company = _companyService.Get(id);
        //    _companyService.Delete(id);
        //    ViewBag.cGroupId = company.CompanyGroupId;
        //    return View("GoBack");
        //}
        //[HttpGet]
        //public IActionResult GetCompanies([FromRoute] int id)
        //{
        //   var companies= _companyService.GetAll(id);
        //    return Json(new{ companies });
        //}

        [HttpGet]
        public IActionResult UpdateCompany([FromRoute] int id)
        {
            ViewBag.id = id;
            return View("UpdateCompany");
        }
        //[HttpPost]
        //public IActionResult UpdateCompany([FromForm] Company company)
        //{
        //    _companyService.Update(company);
        //    return View("GoBack");
        //}


    }
}

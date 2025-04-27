using System.Diagnostics;
using CorporateERP.Models;
using Microsoft.AspNetCore.Mvc;

namespace CorporateERP.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return RedirectToAction("Index","Dashboard", new {area="Admin"});
        }

        public IActionResult Privacy()
        {
            return Ok(new {msg="This is the message"});
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        public IActionResult Register()
        {
            return View();
        }
        public IActionResult login()
        {
            return View();
        }       

        public IActionResult CGroup()
        {
            return RedirectToAction("Index","CGroup");
        }
        public IActionResult UserManagement()
        {
            return RedirectToAction("Index", "UserManagement");
        }

        public IActionResult CreateUser()
        {
            return View();
        }
        public IActionResult CreateCompany()
        {
            return View();
        }


    }
}

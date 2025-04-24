using Microsoft.AspNetCore.Mvc;

namespace CorporateERP.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

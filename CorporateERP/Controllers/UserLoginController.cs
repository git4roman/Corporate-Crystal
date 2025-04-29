using Microsoft.AspNetCore.Mvc;

namespace CorporateERP.Controllers
{
    public class UserLoginController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        //[HttpPost]
        //public IActionResult Index(UserLoginViewModel vm)
        //{
        //    return RedirectToAction("Index","Dashboard", new {area="Admin"});
        //}
    }
}

using System.Security.Claims;
using System.Threading.Tasks;
using CorporateERP.Core.src.UserFeature;
using CorporateERP.DataAccess.Data;
using CorporateERP.DTOs;
using CorporateERP.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CorporateERP.Controllers
{
    public class AuthController : Controller
    {
        private readonly IUserService _userService;
        private readonly AppDbContext _appDbContext;

        public AuthController(IUserService userService, AppDbContext appDbContext)
        {
            _userService = userService;
            _appDbContext = appDbContext;
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [AllowAnonymous]

        [HttpPost]
        public async Task<IActionResult> Login(UserLoginViewModel vm)
        {
            try
            {
                var dto = new UserLoginDto
                {
                    Email = vm.Email,
                    Password = vm.Password
                };
                var user = await _userService.ValidateUserAsync(dto);
                if (user == null)
                {
                    ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                    return View(vm);
                }

                var claims = new List<Claim> {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role.Name),
                };
                var identity = new ClaimsIdentity(claims, "MyCookieAuth");
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync("MyCookieAuth", principal);

                TempData["ToastSuccess"] = "You have logged in successfully!";

                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
            }
            catch (Exception ex)
            {
                TempData["ToastError"] = $"{ex.Message}";
                return RedirectToAction("Login", "Auth");
            }
        }


        public IActionResult AccessDenied()
        {
            return View();
        }

        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("MyCookieAuth");

            TempData["ToastSuccess"] = "You have logged out successfully.";
            return RedirectToAction("Login", "Auth");
        }

    }
}

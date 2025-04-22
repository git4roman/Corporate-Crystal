//using CorporateERP.Data;
//using CorporateERP.DTOs;
//using CorporateERP.Models;
//using CorporateERP.Services.IServices;
//using Microsoft.AspNetCore.Mvc;

//namespace CorporateERP.Controllers
//{
//    public class UserManagementController : Controller
//    {
//        private readonly IUserService _userService;
//        private readonly ILogger<UserManagementController> _logger;
//        private readonly AppDbContext _context;
//        public UserManagementController(IUserService useService, ILogger<UserManagementController> logger, AppDbContext context)
//        {
//            _userService = useService;
//            _logger = logger;
//            _context = context;
//        }

//        public IActionResult Index() {
//            return View("Index");
//        }



//        [HttpPost]
//        public async Task<IActionResult> CreateUser([FromForm] UserDto userDto)
//        {
//            try
//            {
//                var user = _userService.CreateUserAsync(userDto);
//                await _context.SaveChangesAsync();
//                //return Ok("User Created");
//                return RedirectToAction("Index");
//            }
//            catch (Exception ex)
//            {
//                return Json(new { ex.Message, InnerException = ex.InnerException?.Message });
//            }
//        }

//        [HttpPost]
//        public async Task<IActionResult> LoginUser([FromForm] UserLoginDto userDto)
//        {
//            try
//            {
//                var user = await _userService.LoginUser(userDto);
//                Console.WriteLine(user);
//                //await _context.SaveChangesAsync();
//                if (user == null)
//                {
//                    //return BadRequest("Invalid Credentials");
//                    return RedirectToAction("Login", "Home");
//                }
//                //return Ok("Loggedin");
//                return RedirectToAction("Index", "CompanyManagement");
//            }
//            catch (Exception ex)
//            {
//                return Json(new { ex.Message, InnerException = ex.InnerException?.Message });
//            }
//        }
//        [HttpGet]
//        public async Task<IActionResult> DeleteUser(int id)
//        {
//            try
//            {
//                var user = await _context.Users.FindAsync(id);
//                if (user == null)
//                    return NotFound();

//                _context.Users.Remove(user);
//                await _context.SaveChangesAsync();
//                return RedirectToAction("Index");
//                //return Json(new { msg="Successfully Deleted" });

//            }
//            catch (Exception ex)
//            {
//                // Consider logging the exception here
//                return StatusCode(500, new
//                {
//                    ex.Message,
//                    InnerException = ex.InnerException?.Message
//                });
//            }
//        }



//    }
//}

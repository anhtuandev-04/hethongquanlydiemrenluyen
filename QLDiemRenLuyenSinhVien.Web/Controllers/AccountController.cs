using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using QLDiemRenLuyenSinhVien.src.QLDiemRenLuyenSinhVien.Domain.Entities;
using QLDiemRenLuyenSinhVien.Web.Models;
using System.Threading.Tasks;

namespace QLDiemRenLuyenSinhVien.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public AccountController(SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await _signInManager.PasswordSignInAsync(model.Username, model.Password, false, false);
                if (result.Succeeded)
                {
                    var user = await _userManager.FindByNameAsync(model.Username);
                    switch (user.VaiTro)
                    {
                        case "SinhVien":
                            return RedirectToAction("Dashboard", "SinhVien");
                        case "GVCN":
                            return RedirectToAction("Dashboard", "GVCN");
                        case "HoiDong":
                            return RedirectToAction("Dashboard", "HoiDong");
                        case "Admin":
                            return RedirectToAction("Dashboard", "Admin");
                        default:
                            ModelState.AddModelError("", "Vai trò không hợp lệ.");
                            break;
                    }
                }
                ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không đúng.");
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    return RedirectToAction("Login");
                }

                var result = await _userManager.ChangePasswordAsync(user, model.OldPassword, model.NewPassword);
                if (result.Succeeded)
                {
                    await _signInManager.RefreshSignInAsync(user);
                    return RedirectToAction("Dashboard", user.VaiTro);
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }
    }
}

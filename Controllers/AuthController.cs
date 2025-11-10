using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using System.Linq;
using AspnetCoreMvcFull.Models;
using Microsoft.AspNetCore.Authorization;
using AspnetCoreMvcFull.ViewModels;
using AspnetCoreMvcFull.Data; // للوصول إلى قاعدة البيانات
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore; // لاستخدام Include و FirstOrDefaultAsync

namespace AspnetCoreMvcFull.Controllers
{
  public class AuthController : Controller
  {
    private readonly UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly ApplicationDbContext _context;

    public AuthController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager)
    {
      _userManager = userManager;
      _signInManager = signInManager;
    }

    // ===============================================================
    // LOGIN
    // ===============================================================
    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
      if (!ModelState.IsValid)
      {
        return View(model);
      }

      // البحث عن المستخدم
      var user = await _userManager.FindByEmailAsync(model.EmailOrUsername)
          ?? await _userManager.FindByNameAsync(model.EmailOrUsername);

      if (user == null)
      {
        ViewBag.Error = "المستخدم غير موجود.";
        return View("Login");
      }

      var result = await _signInManager.PasswordSignInAsync(user.UserName, model.Password, model.RememberMe, false);

      if (result.Succeeded)
      {
        return RedirectToAction("Index", "Dashboards");
      }

      ViewBag.Error = "كلمة المرور غير صحيحة.";
      return View("Login");
    }

    // ===============================================================
    // LOGOUT
    // ===============================================================
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
      await _signInManager.SignOutAsync();
      return RedirectToAction("Login");
    }

    // ===============================================================
    // REGISTER (ADMIN)
    // ===============================================================
    [HttpGet]
    public IActionResult Register() => View();

    [HttpPost]
    public async Task<IActionResult> Register(string UserName, string Email, string Password)
    {
      var existingUser = await _userManager.FindByEmailAsync(Email);
      if (existingUser != null)
      {
        ViewBag.Error = "This email is already registered.";
        return View("Register");
      }

      var user = new IdentityUser
      {
        UserName = UserName,
        Email = Email,
        EmailConfirmed = true
      };

      var result = await _userManager.CreateAsync(user, Password);

      if (result.Succeeded)
      {
        // لو عندك دور Admin فعلاً في قاعدة البيانات
        if (await _userManager.FindByNameAsync("Admin") == null)
        {
          // تأكد من وجود الدور قبل الإضافة
        }

        await _userManager.AddToRoleAsync(user, "Admin");

        await _signInManager.SignInAsync(user, isPersistent: false);
        return RedirectToAction("Index", "Dashboards");
      }

      ViewBag.Error = string.Join("<br/>", result.Errors.Select(e => e.Description));
      return View("Register");
    }

    public async Task<IActionResult> Profile()
    {
      var currentUser = await _userManager.GetUserAsync(User);
      if (currentUser == null) return Challenge();

      // جهّز الـ ViewModel بالبيانات الأساسية المتوفرة للجميع
      var viewModel = new UserProfileViewModel
      {
        UserName = currentUser.UserName ?? "N/A",
        Email = currentUser.Email ?? "N/A",
        Roles = await _userManager.GetRolesAsync(currentUser)
      };

      // الآن، حاول جلب بيانات الموظف المرتبطة (إن وجدت)
      var employeeProfile = null as Employee;

      // إذا تم العثور على ملف موظف، أضفه إلى الـ ViewModel
      if (employeeProfile != null)
      {
        viewModel.EmployeeProfile = employeeProfile;
      }

      // أرسل الـ ViewModel الكامل إلى الـ View
      return View(viewModel);
    }

  }
}

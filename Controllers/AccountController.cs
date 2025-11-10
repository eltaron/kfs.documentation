using Microsoft.AspNetCore.Authorization; // لإضافة AllowAnonymous
using Microsoft.AspNetCore.Mvc;

namespace AspnetCoreMvcFull.Controllers
{
  public class AccountController : Controller
  {
    // هذا الـ Action سيعرض صفحة "الوصول مرفوض"
    [AllowAnonymous] // للسماح لأي شخص برؤية هذه الصفحة حتى لو لم يكن مسجل دخول
    public IActionResult AccessDenied()
    {
      return View();
    }
  }

}

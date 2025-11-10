using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AspnetCoreMvcFull.ViewModels;
using AspnetCoreMvcFull.Data; // <-- تمت الإضافة للوصول إلى DbContext
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using System.Collections.Generic;

namespace AspnetCoreMvcFull.Controllers
{
  [Authorize(Roles = "Admin")]
  public class UsersController : Controller
  {
    private readonly UserManager<IdentityUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly ApplicationDbContext _context; // <-- تمت الإضافة

    // تم تعديل الـ Constructor
    public UsersController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager, ApplicationDbContext context)
    {
      _userManager = userManager;
      _roleManager = roleManager;
      _context = context; // <-- تمت الإضافة
    }

    // ============= قسم إدارة المستخدمين الكلاسيكي =============

    // GET: Users
    public async Task<IActionResult> Index()
    {
      var users = await _userManager.Users.ToListAsync();
      var userViewModels = new List<UserViewModel>();
      foreach (var user in users)
      {
        userViewModels.Add(new UserViewModel
        {
          UserId = user.Id,
          UserName = user.UserName ?? "",
          Email = user.Email ?? "",
          Roles = await _userManager.GetRolesAsync(user)
        });
      }
      return View(userViewModels);
    }

    // GET: Users/Edit/5
    public async Task<IActionResult> Edit(string id)
    {
      if (string.IsNullOrEmpty(id)) return NotFound();
      var user = await _userManager.FindByIdAsync(id);
      if (user == null) return NotFound();

      var model = new EditUserViewModel
      {
        Id = user.Id,
        UserName = user.UserName ?? "",
        Email = user.Email ?? "",
        SelectedRoles = (await _userManager.GetRolesAsync(user)).ToList(),
        AllRoles = (await _roleManager.Roles.ToListAsync()).Select(r => new SelectListItem
        {
          Value = r.Name ?? "",
          Text = r.Name ?? ""
        }).ToList()
      };
      return View(model);
    }


    // POST: Users/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditUserViewModel model)
    {
      if (ModelState.IsValid)
      {
        var user = await _userManager.FindByIdAsync(model.Id);
        if (user == null) return NotFound();

        user.UserName = model.UserName;
        user.Email = model.Email;
        await _userManager.UpdateAsync(user);

        if (!string.IsNullOrEmpty(model.NewPassword))
        {
          var token = await _userManager.GeneratePasswordResetTokenAsync(user);
          await _userManager.ResetPasswordAsync(user, token, model.NewPassword);
        }

        var currentRoles = await _userManager.GetRolesAsync(user);
        await _userManager.RemoveFromRolesAsync(user, currentRoles);
        if (model.SelectedRoles != null && model.SelectedRoles.Any())
        {
          await _userManager.AddToRolesAsync(user, model.SelectedRoles);
        }

        TempData["Success"] = "تم تحديث بيانات المستخدم بنجاح ✅";
        return RedirectToAction(nameof(Index));
      }

      model.AllRoles = await _roleManager.Roles
          .Select(r => new SelectListItem { Value = r.Name ?? "", Text = r.Name ?? "" })
          .ToListAsync();
      return View(model);
    }

    // GET: Users/Delete/5
    public async Task<IActionResult> Delete(string id)
    {
      if (string.IsNullOrEmpty(id)) return NotFound();

      if (id == _userManager.GetUserId(User))
      {
        TempData["Error"] = "لا يمكنك حذف حسابك الخاص. ❌";
        return RedirectToAction(nameof(Index));
      }

      var user = await _userManager.FindByIdAsync(id);
      if (user == null) return NotFound();
      return View(user);
    }

    // POST: Users/Delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
      var user = await _userManager.FindByIdAsync(id);
      if (user != null)
      {
        // فك ربط الموظف قبل حذف المستخدم
        var employee = await _context.Employees.FirstOrDefaultAsync(e => e.ApplicationUserId == id);
        if (employee != null)
        {
          employee.ApplicationUserId = null;
          _context.Update(employee);
          await _context.SaveChangesAsync();
        }

        var result = await _userManager.DeleteAsync(user);
        if (result.Succeeded)
        {
          TempData["Success"] = "تم حذف المستخدم بنجاح 🗑️";
        }
        else
        {
          // في حالة الفشل، أضف رسالة خطأ
          TempData["Error"] = "فشل حذف المستخدم. قد يكون مرتبطًا ببيانات أخرى.";
        }
      }
      return RedirectToAction(nameof(Index));
    }


    // ============= قسم إنشاء مستخدم لموظف =============

    // GET: /Users/CreateForEmployee/{employeeId}
    public async Task<IActionResult> CreateForEmployee(int employeeId)
    {
      var employee = await _context.Employees.FindAsync(employeeId);
      if (employee == null) return NotFound();

      if (!string.IsNullOrEmpty(employee.ApplicationUserId))
      {
        TempData["Error"] = "هذا الموظف لديه حساب بالفعل.";
        return RedirectToAction("Details", "Employees", new { id = employeeId });
      }

      ViewData["EmployeeId"] = employee.Id;
      ViewData["EmployeeName"] = employee.FullName;
      ViewData["Roles"] = await _roleManager.Roles.ToListAsync();
      return View();
    }

    // POST: /Users/CreateForEmployee
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateForEmployee(int employeeId, string userName, string email, string password, string role)
    {
      var employee = await _context.Employees.FindAsync(employeeId);
      if (employee == null) ModelState.AddModelError("", "لم يتم العثور على الموظف.");

      if (ModelState.IsValid)
      {
        var user = new IdentityUser { UserName = userName, Email = email, EmailConfirmed = true };
        var result = await _userManager.CreateAsync(user, password);

        if (result.Succeeded)
        {
          if (!string.IsNullOrEmpty(role)) await _userManager.AddToRoleAsync(user, role);

          employee.ApplicationUserId = user.Id;
          _context.Update(employee);
          await _context.SaveChangesAsync();

          TempData["Success"] = $"تم إنشاء حساب دخول للموظف {employee.FullName} بنجاح.";
          return RedirectToAction("Details", "Employees", new { id = employeeId });
        }

        foreach (var error in result.Errors) ModelState.AddModelError("", error.Description);
      }

      ViewData["EmployeeId"] = employeeId;
      ViewData["EmployeeName"] = employee?.FullName;
      ViewData["Roles"] = await _roleManager.Roles.ToListAsync();
      return View();
    }
  }
}

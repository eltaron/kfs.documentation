using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using System;

namespace AspnetCoreMvcFull.Controllers
{
  [Authorize(Roles = "Admin")]
  public class RolesController : Controller
  {
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly UserManager<IdentityUser> _userManager;

    private readonly List<string> _protectedRoles = new List<string> { "Admin", "HRManager", "Employee" };

    public RolesController(RoleManager<IdentityRole> roleManager, UserManager<IdentityUser> userManager)
    {
      _roleManager = roleManager;
      _userManager = userManager;
    }

    // GET: Roles
    public async Task<IActionResult> Index()
    {
      var roles = await _roleManager.Roles.ToListAsync();
      // تمرير قائمة الأدوار المحمية إلى الـ View للتحقق منها
      ViewData["ProtectedRoles"] = _protectedRoles;
      return View(roles);
    }

    // GET: Roles/Create
    public IActionResult Create()
    {
      return View(new IdentityRole());
    }

    // POST: Roles/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(IdentityRole role)
    {
      if (!string.IsNullOrEmpty(role.Name))
      {
        if (await _roleManager.RoleExistsAsync(role.Name.Trim()))
        {
          ModelState.AddModelError("Name", "هذا الدور موجود بالفعل.");
        }
        else
        {
          role.Name = role.Name.Trim();
          var result = await _roleManager.CreateAsync(role);
          if (result.Succeeded)
          {
            TempData["Success"] = "تم إنشاء الدور بنجاح ✅";
            return RedirectToAction(nameof(Index));
          }
          foreach (var error in result.Errors)
          {
            ModelState.AddModelError("", error.Description);
          }
        }
      }
      else
      {
        ModelState.AddModelError("Name", "اسم الدور مطلوب.");
      }
      return View(role);
    }

    // GET: Roles/Edit/5
    public async Task<IActionResult> Edit(string id)
    {
      if (string.IsNullOrEmpty(id)) return NotFound();
      var role = await _roleManager.FindByIdAsync(id);
      if (role == null) return NotFound();

      if (_protectedRoles.Contains(role.Name ?? "", StringComparer.OrdinalIgnoreCase))
      {
        TempData["Error"] = "لا يمكن تعديل هذا الدور لأنه دور أساسي في النظام. ❌";
        return RedirectToAction(nameof(Index));
      }
      return View(role);
    }

    // POST: Roles/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, IdentityRole roleModel)
    {
      var role = await _roleManager.FindByIdAsync(id);
      if (role == null) return NotFound();

      if (_protectedRoles.Contains(role.Name ?? "", StringComparer.OrdinalIgnoreCase))
      {
        TempData["Error"] = "لا يمكن تعديل هذا الدور. ❌";
        return RedirectToAction(nameof(Index));
      }

      if (!string.IsNullOrEmpty(roleModel.Name))
      {
        role.Name = roleModel.Name.Trim();
        var result = await _roleManager.UpdateAsync(role);
        if (result.Succeeded)
        {
          TempData["Success"] = "تم تعديل الدور بنجاح ✅";
          return RedirectToAction(nameof(Index));
        }
        foreach (var error in result.Errors)
        {
          ModelState.AddModelError("Name", error.Description);
        }
      }
      else
      {
        ModelState.AddModelError("Name", "اسم الدور مطلوب.");
      }
      return View(roleModel);
    }

    // GET: Roles/Delete/5  <-- تمت إعادته
    public async Task<IActionResult> Delete(string id)
    {
      if (string.IsNullOrEmpty(id)) return NotFound();
      var role = await _roleManager.FindByIdAsync(id);
      if (role == null) return NotFound();

      if (_protectedRoles.Contains(role.Name ?? "", StringComparer.OrdinalIgnoreCase))
      {
        TempData["Error"] = "لا يمكن حذف هذا الدور لأنه دور أساسي في النظام. ❌";
        return RedirectToAction(nameof(Index));
      }

      var usersInRole = await _userManager.GetUsersInRoleAsync(role.Name ?? "");
      if (usersInRole.Any())
      {
        TempData["Error"] = $"لا يمكن حذف دور '{role.Name}' لوجود مستخدمين مرتبطين به. ❌";
        return RedirectToAction(nameof(Index));
      }

      return View(role); // عرض صفحة تأكيد الحذف
    }

    // POST: Roles/Delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
      var role = await _roleManager.FindByIdAsync(id);
      if (role != null)
      {
        var result = await _roleManager.DeleteAsync(role);
        if (result.Succeeded)
        {
          TempData["Success"] = "تم حذف الدور بنجاح 🗑️";
        }
      }
      return RedirectToAction(nameof(Index));
    }
  }
}

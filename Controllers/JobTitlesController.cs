using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AspnetCoreMvcFull.Models;
using AspnetCoreMvcFull.Data;
using Microsoft.AspNetCore.Authorization; // تأكد من وجود هذا

namespace AspnetCoreMvcFull.Controllers
{
    [Authorize(Roles = "Admin")]
    public class JobTitlesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public JobTitlesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: JobTitles
        public async Task<IActionResult> Index()
        {
            var jobTitles = await _context.JobTitles.ToListAsync();
            return View(jobTitles);
        }

        // GET: JobTitles/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: JobTitles/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name")] JobTitle jobTitle)
        {
            if (ModelState.IsValid)
            {
                _context.Add(jobTitle);
                await _context.SaveChangesAsync();

                // --- تحسين: إضافة رسالة نجاح ---
                TempData["Success"] = "تمت إضافة المسمى الوظيفي بنجاح ✅";
                return RedirectToAction(nameof(Index));
            }
            return View(jobTitle);
        }

        // GET: JobTitles/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var jobTitle = await _context.JobTitles.FindAsync(id);
            if (jobTitle == null) return NotFound();

            return View(jobTitle);
        }

        // POST: JobTitles/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name")] JobTitle jobTitle)
        {
            if (id != jobTitle.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(jobTitle);
                    await _context.SaveChangesAsync();

                    // --- تحسين: إضافة رسالة نجاح ---
                    TempData["Success"] = "تم تعديل المسمى الوظيفي بنجاح ✅";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!JobTitleExists(jobTitle.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(jobTitle);
        }

        // GET: JobTitles/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var jobTitle = await _context.JobTitles
                .FirstOrDefaultAsync(m => m.Id == id);

            if (jobTitle == null) return NotFound();

            return View(jobTitle);
        }

        // POST: JobTitles/Delete/5
        [HttpPost, ActionName("Delete")] // تصحيح: اسم الـ Action هو "Delete" ليتطابق مع الفورم
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var jobTitle = await _context.JobTitles.FindAsync(id);
            if (jobTitle == null)
            {
                return NotFound();
            }

            // --- تحسين: التحقق من وجود موظفين قبل الحذف ---
            var hasEmployees = await _context.Employees.AnyAsync(e => e.JobTitleId == id);
            if (hasEmployees)
            {
                // إذا كان هناك موظفون، امنع الحذف وأرسل رسالة خطأ
                TempData["Error"] = "لا يمكن حذف هذا المسمى لأنه مرتبط بموظفين حاليين. ❌";
                return RedirectToAction(nameof(Index));
            }
            // ---------------------------------------------------

            _context.JobTitles.Remove(jobTitle);
            await _context.SaveChangesAsync();

            // --- تحسين: إضافة رسالة نجاح ---
            TempData["Success"] = "تم حذف المسمى الوظيفي بنجاح 🗑️";
            return RedirectToAction(nameof(Index));
        }

        private bool JobTitleExists(int id)
        {
            return _context.JobTitles.Any(e => e.Id == id);
        }

        // ملاحظة: الـ action Details غير ضروري هنا ويمكن حذفه لتبسيط الكود.
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AspnetCoreMvcFull.Models;
using AspnetCoreMvcFull.Data;
using AspnetCoreMvcFull.ViewModels; // <-- إضافة using للـ ViewModels
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting; // <-- مهم جداً لرفع الملفات
using System.IO;                   // <-- مهم جداً للتعامل مع الملفات
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using System;

namespace AspnetCoreMvcFull.Controllers
{
  [Authorize(Roles = "Admin,HRManager")]
  public class EmployeesController : Controller
  {
    private readonly ApplicationDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly IWebHostEnvironment _webHostEnvironment; // <-- لحفظ الملفات

    public EmployeesController(ApplicationDbContext context, UserManager<IdentityUser> userManager, IWebHostEnvironment webHostEnvironment)
    {
      _context = context;
      _userManager = userManager;
      _webHostEnvironment = webHostEnvironment; // <-- حقن الخدمة
    }

    // ================== عرض جميع الموظفين (مع منطق الصلاحيات) ==================
    public async Task<IActionResult> Index()
    {
      var employeesQuery = _context.Employees
          .Include(e => e.Department)
          .Include(e => e.JobTitle)
          .AsQueryable();

      if (User.IsInRole("Admin"))
      {
        var allEmployees = await employeesQuery.ToListAsync();
        return View(allEmployees);
      }

      var currentUser = await _userManager.GetUserAsync(User);
      if (currentUser == null) return Challenge();

      var currentEmployeeManager = await _context.Employees
          .FirstOrDefaultAsync(e => e.ApplicationUserId == currentUser.Id);

      if (currentEmployeeManager?.DepartmentId != null)
      {
        int managerDepartmentId = currentEmployeeManager.DepartmentId.Value;
        var departmentEmployees = await employeesQuery
            .Where(e => e.DepartmentId == managerDepartmentId)
            .ToListAsync();
        return View(departmentEmployees);
      }
      return View(new List<Employee>());
    }

    // GET: Employees/Create
    public IActionResult Create()
    {
      ViewData["Departments"] = _context.Departments.ToList();
      ViewData["JobTitles"] = _context.JobTitles.ToList();
      return View(new CreateEmployeeViewModel());
    }

    // POST: Employees/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateEmployeeViewModel model)
    {
      if (ModelState.IsValid)
      {
        // الخطوة 1: إنشاء وحفظ الموظف بكل بياناته
        var employee = new Employee
        {
          // بيانات أساسية ووظيفية
          FullName = model.FullName,
          NationalId = model.NationalId,
          DateOfBirth = model.DateOfBirth,
          Gender = model.Gender,
          PhoneNumber = model.PhoneNumber,
          PersonalEmail = model.PersonalEmail,
          Address = model.Address,
          EmployeeCode = model.EmployeeCode,
          HireDate = model.HireDate,
          DepartmentId = model.DepartmentId,
          JobTitleId = model.JobTitleId,
          IsActive = model.IsActive,
          SocialInsuranceNumber = model.SocialInsuranceNumber,
          // بيانات التطوير والتقييم
          LastPerformanceReport = model.LastPerformanceReport,
          TrainingCourses = model.TrainingCourses,
          Achievements = model.Achievements,
          AppreciationNotes = model.AppreciationNotes,
          PreviousJobs = model.PreviousJobs
        };
        _context.Add(employee);
        await _context.SaveChangesAsync(); // <-- حفظ الموظف للحصول على ID

        // الخطوة 2: إنشاء وحفظ تفاصيل الراتب المرتبطة بالموظف
        var salaryDetail = new SalaryDetail
        {
          EmployeeId = employee.Id,
          EffectiveDate = DateTime.Now,
          BasicSalary = model.BasicSalary,
          HousingAllowance = model.HousingAllowance,
          TransportationAllowance = model.TransportationAllowance,
          OtherAllowances = model.OtherAllowances,
          SocialInsuranceDeduction = model.SocialInsuranceDeduction,
          TaxDeduction = model.TaxDeduction,
          OtherDeductions = model.OtherDeductions,
          UnpaidLeaveInstallment = model.UnpaidLeaveInstallment,
          PreviousPeriodInstallment = model.PreviousPeriodInstallment,
          ReplacementInstallment = model.ReplacementInstallment,
          RevenueDeduction = model.RevenueDeduction,
          CreditorsDeduction = model.CreditorsDeduction
        };
        _context.Add(salaryDetail);

        // الخطوة 3: معالجة وحفظ المرفقات (إن وجدت)
        if (model.Attachments != null && model.Attachments.Count > 0)
        {
          string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "attachments");
          if (!Directory.Exists(uploadsFolder))
          {
            Directory.CreateDirectory(uploadsFolder);
          }

          foreach (var file in model.Attachments)
          {
            string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(file.FileName);
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
              await file.CopyToAsync(fileStream);
            }

            var attachment = new EmployeeAttachment
            {
              EmployeeId = employee.Id,
              FileName = file.FileName,
              StoredFileName = uniqueFileName,
              ContentType = file.ContentType,
              UploadDate = DateTime.Now
            };
            _context.Add(attachment);
          }
        }

        await _context.SaveChangesAsync(); // <-- حفظ بيانات الراتب والمرفقات معاً

        TempData["Success"] = "تمت إضافة ملف الموظف الكامل بنجاح ✅";
        return RedirectToAction(nameof(Index));
      }

      // في حال وجود خطأ، أعد ملء القوائم المنسدلة
      ViewData["Departments"] = _context.Departments.ToList();
      ViewData["JobTitles"] = _context.JobTitles.ToList();
      return View(model);
    }

    // باقي الـ Actions (Details, Edit, Delete...) تبقى كما هي حالياً
    // ... (الكود السابق لـ Details, Edit, Delete هنا)

    // ================== تفاصيل موظف واحد ==================
    public async Task<IActionResult> Details(int? id)
    {
      if (id == null) return NotFound();

      // جلب الموظف مع كل علاقاته (الإدارة، الوظيفة، المرفقات)
      var employee = await _context.Employees
          .Include(e => e.Department)
          .Include(e => e.JobTitle)
          .Include(e => e.Attachments)
          .AsNoTracking() // تحسين الأداء لأننا لن نعدل البيانات هنا
          .FirstOrDefaultAsync(e => e.Id == id);

      if (employee == null) return NotFound();

      // التحقق الأمني لـ HR Manager
      if (User.IsInRole("HRManager"))
      {
        var managerDeptId = await GetManagerDepartmentIdAsync();
        if (employee.DepartmentId != managerDeptId)
        {
          return Forbid();
        }
      }

      // جلب آخر سجل راتب فعال لهذا الموظف
      var salaryDetail = await _context.SalaryDetails
          .AsNoTracking()
          .Where(s => s.EmployeeId == id)
          .OrderByDescending(s => s.EffectiveDate)
          .FirstOrDefaultAsync();

      // إنشاء الـ ViewModel وتعبئته بالبيانات
      var viewModel = new EmployeeDetailsViewModel
      {
        Employee = employee,
        SalaryDetail = salaryDetail
      };

      return View(viewModel);
    }

    // أضف هذا الـ Action الجديد في نهاية الـ Controller لتحميل المرفقات
    // GET: Employees/DownloadAttachment/5
    public async Task<IActionResult> DownloadAttachment(int id)
    {
      var attachment = await _context.EmployeeAttachments
                                    .Include(a => a.Employee)
                                    .FirstOrDefaultAsync(a => a.Id == id);
      if (attachment == null) return NotFound();

      // يمكنك إضافة تحقق أمني هنا للتأكد من أن المستخدم الحالي له الحق في رؤية ملفات هذا الموظف

      var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "attachments");
      var filePath = Path.Combine(uploadsFolder, attachment.StoredFileName);

      if (!System.IO.File.Exists(filePath)) return NotFound();

      var memory = new MemoryStream();
      using (var stream = new FileStream(filePath, FileMode.Open))
      {
        await stream.CopyToAsync(memory);
      }
      memory.Position = 0;

      // إرجاع الملف للتحميل باسمه الأصلي
      return File(memory, attachment.ContentType ?? "application/octet-stream", attachment.FileName);
    }

    // ================== صفحة تعديل الموظف ==================
    // GET: Employees/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
      if (id == null) return NotFound();

      // جلب الموظف مع مرفقاته الحالية
      var employee = await _context.Employees
                                   .Include(e => e.Attachments) // <-- مهم جداً لجلب المرفقات
                                   .FirstOrDefaultAsync(e => e.Id == id);

      if (employee == null) return NotFound();

      // التحقق الأمني لـ HR Manager
      if (User.IsInRole("HRManager"))
      {
        var managerDeptId = await GetManagerDepartmentIdAsync();
        if (employee.DepartmentId != managerDeptId) return Forbid();
      }

      var salaryDetail = await _context.SalaryDetails
                                       .AsNoTracking()
                                       .FirstOrDefaultAsync(s => s.EmployeeId == id);

      // تحويل البيانات من الـ Models إلى الـ ViewModel
      var viewModel = new EditEmployeeViewModel
      {
        Id = employee.Id,
        FullName = employee.FullName,
        // ... (كل الخصائص الأخرى كما كانت)
        NationalId = employee.NationalId,
        DateOfBirth = employee.DateOfBirth,
        Gender = employee.Gender,
        PhoneNumber = employee.PhoneNumber,
        PersonalEmail = employee.PersonalEmail,
        Address = employee.Address,
        EmployeeCode = employee.EmployeeCode,
        HireDate = employee.HireDate,
        DepartmentId = employee.DepartmentId,
        JobTitleId = employee.JobTitleId,
        IsActive = employee.IsActive,
        SocialInsuranceNumber = employee.SocialInsuranceNumber,
        LastPerformanceReport = employee.LastPerformanceReport,
        TrainingCourses = employee.TrainingCourses,
        Achievements = employee.Achievements,
        AppreciationNotes = employee.AppreciationNotes,
        PreviousJobs = employee.PreviousJobs,
        BasicSalary = salaryDetail?.BasicSalary ?? 0,
        HousingAllowance = salaryDetail?.HousingAllowance ?? 0,
        TransportationAllowance = salaryDetail?.TransportationAllowance ?? 0,
        OtherAllowances = salaryDetail?.OtherAllowances ?? 0,
        SocialInsuranceDeduction = salaryDetail?.SocialInsuranceDeduction ?? 0,
        TaxDeduction = salaryDetail?.TaxDeduction ?? 0,
        OtherDeductions = salaryDetail?.OtherDeductions ?? 0,
        UnpaidLeaveInstallment = salaryDetail?.UnpaidLeaveInstallment ?? 0,
        PreviousPeriodInstallment = salaryDetail?.PreviousPeriodInstallment ?? 0,
        ReplacementInstallment = salaryDetail?.ReplacementInstallment ?? 0,
        RevenueDeduction = salaryDetail?.RevenueDeduction ?? 0,
        CreditorsDeduction = salaryDetail?.CreditorsDeduction ?? 0,

        // ==== هذا هو الجزء الجديد والمهم ====
        CurrentAttachments = employee.Attachments.ToList()
      };

      ViewData["Departments"] = await _context.Departments.ToListAsync();
      ViewData["JobTitles"] = await _context.JobTitles.ToListAsync();
      return View(viewModel);
    }

    // POST: Employees/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EditEmployeeViewModel model)
    {
      if (id != model.Id) return NotFound();

      if (ModelState.IsValid)
      {
        // جلب الموظف الحالي من قاعدة البيانات لتحديثه
        var employeeInDb = await _context.Employees.FindAsync(id);
        if (employeeInDb == null) return NotFound();

        // تحديث بيانات الموظف الأساسية والوظيفية
        employeeInDb.FullName = model.FullName;
        employeeInDb.NationalId = model.NationalId;
        // ... (تحديث كل خصائص الموظف بنفس الطريقة)
        employeeInDb.DateOfBirth = model.DateOfBirth;
        employeeInDb.Gender = model.Gender;
        employeeInDb.PhoneNumber = model.PhoneNumber;
        employeeInDb.PersonalEmail = model.PersonalEmail;
        employeeInDb.Address = model.Address;
        employeeInDb.EmployeeCode = model.EmployeeCode;
        employeeInDb.HireDate = model.HireDate;
        employeeInDb.DepartmentId = model.DepartmentId;
        employeeInDb.JobTitleId = model.JobTitleId;
        employeeInDb.IsActive = model.IsActive;
        employeeInDb.SocialInsuranceNumber = model.SocialInsuranceNumber;
        employeeInDb.LastPerformanceReport = model.LastPerformanceReport;
        employeeInDb.TrainingCourses = model.TrainingCourses;
        employeeInDb.Achievements = model.Achievements;
        employeeInDb.AppreciationNotes = model.AppreciationNotes;
        employeeInDb.PreviousJobs = model.PreviousJobs;

        _context.Update(employeeInDb);

        // تحديث أو إنشاء بيانات الراتب
        var salaryDetailInDb = await _context.SalaryDetails.FirstOrDefaultAsync(s => s.EmployeeId == id);
        if (salaryDetailInDb != null)
        {
          // تحديث السجل الموجود
          salaryDetailInDb.BasicSalary = model.BasicSalary;
          salaryDetailInDb.HousingAllowance = model.HousingAllowance;
          // ... (تحديث كل خصائص الراتب بنفس الطريقة)
          salaryDetailInDb.TransportationAllowance = model.TransportationAllowance;
          salaryDetailInDb.OtherAllowances = model.OtherAllowances;
          salaryDetailInDb.SocialInsuranceDeduction = model.SocialInsuranceDeduction;
          salaryDetailInDb.TaxDeduction = model.TaxDeduction;
          salaryDetailInDb.OtherDeductions = model.OtherDeductions;
          salaryDetailInDb.UnpaidLeaveInstallment = model.UnpaidLeaveInstallment;
          salaryDetailInDb.PreviousPeriodInstallment = model.PreviousPeriodInstallment;
          salaryDetailInDb.ReplacementInstallment = model.ReplacementInstallment;
          salaryDetailInDb.RevenueDeduction = model.RevenueDeduction;
          salaryDetailInDb.CreditorsDeduction = model.CreditorsDeduction;
          _context.Update(salaryDetailInDb);
        }
        else
        {
          // إنشاء سجل جديد إذا لم يكن موجوداً
          var newSalaryDetail = new SalaryDetail { EmployeeId = id, /*... باقي الخصائص ...*/ };
          _context.Add(newSalaryDetail);
        }

        // معالجة المرفقات الجديدة (نفس كود الإنشاء)
        // ... (يمكن إضافة كود رفع المرفقات هنا)

        await _context.SaveChangesAsync();
        TempData["Success"] = "تم تعديل بيانات الموظف بنجاح ✅";
        return RedirectToAction(nameof(Index));
      }

      // في حال وجود خطأ، أعد تحميل البيانات اللازمة للـ View
      ViewData["Departments"] = _context.Departments.ToList();
      ViewData["JobTitles"] = _context.JobTitles.ToList();
      return View(model);
    }
    // ================== حذف الموظف ==================
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
      if (id == null) return NotFound();
      var employee = await _context.Employees.Include(e => e.Department).FirstOrDefaultAsync(e => e.Id == id);
      if (employee == null) return NotFound();
      return View(employee);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
      var employee = await _context.Employees.FindAsync(id);
      if (employee != null)
      {
        // (ملاحظة: يجب إضافة منطق لحذف الملفات المرفقة من السيرفر هنا لاحقاً)
        _context.Employees.Remove(employee);
        await _context.SaveChangesAsync();
        TempData["Success"] = "تم حذف الموظف بنجاح 🗑️";
      }
      return RedirectToAction(nameof(Index));
    }

    // ================== دوال مساعدة ==================
    private bool EmployeeExists(int id)
    {
      return _context.Employees.Any(e => e.Id == id);
    }

    private async Task<int?> GetManagerDepartmentIdAsync()
    {
      var currentUser = await _userManager.GetUserAsync(User);
      if (currentUser == null) return null;
      var manager = await _context.Employees.FirstOrDefaultAsync(e => e.ApplicationUserId == currentUser.Id);
      return manager?.DepartmentId;
    }
  }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AspnetCoreMvcFull.Models;
using Microsoft.EntityFrameworkCore;
using AspnetCoreMvcFull.Data;
using Microsoft.AspNetCore.Identity; // لاستخدام UserManager
using System.Linq;
using System.Threading.Tasks;

namespace AspnetCoreMvcFull.Controllers
{
    [Authorize] // كل المستخدمين يجب أن يكونوا مسجلين للدخول
    public class DashboardsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager; // إضافة UserManager

        public DashboardsController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var model = new DashboardViewModel();
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                // إذا لم يتم العثور على المستخدم، أعده لصفحة الدخول
                return Challenge();
            }

            // ========================= لوحة تحكم الـ ADMIN (رؤية شاملة) =========================
            if (User.IsInRole("Admin"))
            {
                model.TotalEmployees = await _context.Employees.CountAsync();
                model.TotalRequests = await _context.Requests.CountAsync();
                model.PendingRequests = await _context.Requests.CountAsync(r => r.Status == "Pending");
                model.ApprovedRequests = await _context.Requests.CountAsync(r => r.Status == "Approved");
                model.RejectedRequests = await _context.Requests.CountAsync(r => r.Status == "Rejected");
                model.TotalRequestTypes = await _context.RequestTypes.CountAsync();
                model.RecentRequests = await _context.Requests
                    .Include(r => r.Employee)
                    .Include(r => r.RequestType)
                    .OrderByDescending(r => r.RequestDate)
                    .Take(5)
                    .ToListAsync();
            }
            // ========================= لوحة تحكم الـ HR MANAGER (بيانات إدارته فقط) =========================
            else if (User.IsInRole("HRManager"))
            {
                var managerEmployee = await _context.Employees
                                           .FirstOrDefaultAsync(e => e.ApplicationUserId == currentUser.Id);

                if (managerEmployee?.DepartmentId != null)
                {
                    int departmentId = managerEmployee.DepartmentId.Value;

                    // استعلام أساسي لطلبات الموظفين في نفس القسم
                    var requestsInDepartmentQuery = _context.Requests
                                                            .Where(r => r.Employee.DepartmentId == departmentId);

                    model.TotalEmployees = await _context.Employees.CountAsync(e => e.DepartmentId == departmentId);
                    model.TotalRequests = await requestsInDepartmentQuery.CountAsync();
                    model.PendingRequests = await requestsInDepartmentQuery.CountAsync(r => r.Status == "Pending");
                    model.ApprovedRequests = await requestsInDepartmentQuery.CountAsync(r => r.Status == "Approved");
                    model.RejectedRequests = await requestsInDepartmentQuery.CountAsync(r => r.Status == "Rejected");
                    model.RecentRequests = await requestsInDepartmentQuery
                        .Include(r => r.Employee)
                        .Include(r => r.RequestType)
                        .OrderByDescending(r => r.RequestDate)
                        .Take(5)
                        .ToListAsync();
                }
            }
            // ========================= لوحة تحكم الـ EMPLOYEE (بياناته الشخصية فقط) =========================
            else if (User.IsInRole("Employee"))
            {
                var currentEmployee = await _context.Employees
                                          .AsNoTracking() // لتحسين الأداء لأننا لن نعدل
                                          .FirstOrDefaultAsync(e => e.ApplicationUserId == currentUser.Id);

                if (currentEmployee != null)
                {
                    // استعلام أساسي لطلبات الموظف الحالي فقط
                    var myRequestsQuery = _context.Requests.Where(r => r.EmployeeId == currentEmployee.Id);

                    model.TotalRequests = await myRequestsQuery.CountAsync();
                    model.PendingRequests = await myRequestsQuery.CountAsync(r => r.Status == "Pending");
                    model.ApprovedRequests = await myRequestsQuery.CountAsync(r => r.Status == "Approved");
                    model.RejectedRequests = await myRequestsQuery.CountAsync(r => r.Status == "Rejected");
                    model.RecentRequests = await myRequestsQuery
                        .Include(r => r.RequestType) // لا نحتاج لجلب بيانات الموظف لأنه هو نفسه
                        .OrderByDescending(r => r.RequestDate)
                        .Take(5)
                        .ToListAsync();

                    // هذه الإحصائية لا تهمه
                    model.TotalEmployees = 0;
                }
            }

            return View(model);
        }
    }
}

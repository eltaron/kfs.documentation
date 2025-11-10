using AspnetCoreMvcFull.Models;

namespace AspnetCoreMvcFull.ViewModels
{
    public class EmployeeDetailsViewModel
    {
        public required Employee Employee { get; set; }

        // نجعله nullable لأنه قد يوجد موظف بدون بيانات مالية مسجلة بعد
        public SalaryDetail? SalaryDetail { get; set; }
    }
}

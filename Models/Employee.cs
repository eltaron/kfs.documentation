using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic; // Required for ICollection

namespace AspnetCoreMvcFull.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public required string FullName { get; set; }       // اسم الموظف
        public string? EmployeeCode { get; set; }           // كود الموظف
        public string? NationalId { get; set; }             // الرقم القومي
        public DateTime DateOfBirth { get; set; }          // تاريخ الميلاد
        public DateTime HireDate { get; set; }             // تاريخ التعيين
        public string? Gender { get; set; }                 // الجنس
        public string? MaritalStatus { get; set; }          // الحالة الاجتماعية
        public string? Address { get; set; }                // العنوان
        public string? PhoneNumber { get; set; }            // رقم الهاتف
        public string? PersonalEmail { get; set; }          // البريد الشخصي
        public bool IsActive { get; set; } = true;         // هل الموظف في الخدمة؟

        // ============= حقول إضافية جديدة =============
        public string? SocialInsuranceNumber { get; set; }  // الرقم التأميني
        public string? LastPerformanceReport { get; set; }  // اخر تقرير كفاءة

        // ملاحظة: هذه الحقول يمكن أن تكون جداول منفصلة في نظام متقدم،
        // ولكن كبداية، استخدام حقول نصية (textarea) مناسب جداً.
        public string? TrainingCourses { get; set; }        // الدورات التدريبية (نص متعدد الأسطر)
        public string? Achievements { get; set; }           // أهم الإنجازات (نص متعدد الأسطر)
        public string? AppreciationNotes { get; set; }      // ملاحظات شكر وتقدير
        public string? PreviousJobs { get; set; }           // الوظائف السابقة (نص متعدد الأسطر)

        // ============= العلاقات (Foreign Keys) =============

        // --- علاقة مع الهيكل التنظيمي ---
        public int? DepartmentId { get; set; }
        public virtual Department? Department { get; set; } // الإدارة

        public int? JobTitleId { get; set; }
        public virtual JobTitle? JobTitle { get; set; }     // المسمى الوظيفي

        // --- علاقة مع المستخدم الذي يمكنه تسجيل الدخول للنظام ---
        [ForeignKey("User")]
        public string? ApplicationUserId { get; set; }
        public virtual IdentityUser? User { get; set; }

        // --- علاقة مع المرفقات (الأهم) ---
        // هذه الخاصية تمثل أن الموظف الواحد يمكن أن يكون له "مجموعة" من المرفقات
        public virtual ICollection<EmployeeAttachment> Attachments { get; set; } = new List<EmployeeAttachment>();
    }
}

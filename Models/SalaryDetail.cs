using System; // Required for DateTime
using System.ComponentModel.DataAnnotations.Schema;

namespace AspnetCoreMvcFull.Models
{
    // يمثل تفاصيل الراتب الخاصة بموظف في فترة معينة
    public class SalaryDetail
    {
        public int Id { get; set; }

        // --- علاقة مع الموظف ---
        public int EmployeeId { get; set; }
        public virtual Employee? Employee { get; set; }

        public DateTime EffectiveDate { get; set; } // تاريخ بدء سريان هذا الراتب

        // ============= الاستحقاقات =============
        [Column(TypeName = "decimal(18,2)")]
        public decimal BasicSalary { get; set; } // الأجر الأساسي

        [Column(TypeName = "decimal(18,2)")]
        public decimal HousingAllowance { get; set; } // بدل سكن

        [Column(TypeName = "decimal(18,2)")]
        public decimal TransportationAllowance { get; set; } // بدل انتقال

        [Column(TypeName = "decimal(18,2)")]
        public decimal OtherAllowances { get; set; } // بدلات أخرى


        // ============= الاستقطاعات (Deductions) =============

        // --- الاستقطاعات الأساسية ---
        [Column(TypeName = "decimal(18,2)")]
        public decimal SocialInsuranceDeduction { get; set; } // خصم تأمينات اجتماعية

        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxDeduction { get; set; } // خصم ضرائب

        [Column(TypeName = "decimal(18,2)")]
        public decimal OtherDeductions { get; set; } // خصومات أخرى

        // --- الاستقطاعات الإضافية الجديدة (الأقساط وغيرها) ---
        [Column(TypeName = "decimal(18,2)")]
        public decimal UnpaidLeaveInstallment { get; set; } // قسط اجازة بدون مرتب

        [Column(TypeName = "decimal(18,2)")]
        public decimal PreviousPeriodInstallment { get; set; } // قسط مدة سابقة

        [Column(TypeName = "decimal(18,2)")]
        public decimal ReplacementInstallment { get; set; } // قسط استبدال

        [Column(TypeName = "decimal(18,2)")]
        public decimal RevenueDeduction { get; set; } // استقطاع لحساب الإيرادات

        [Column(TypeName = "decimal(18,2)")]
        public decimal CreditorsDeduction { get; set; } // استقطاع لحساب دائنون
    }
}

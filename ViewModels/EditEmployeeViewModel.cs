using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using AspnetCoreMvcFull.Models; // <-- إضافة using مهمة جداً لـ EmployeeAttachment

namespace AspnetCoreMvcFull.ViewModels
{
  public class EditEmployeeViewModel
  {
    // ID الموظف مهم جداً هنا لتحديد السجل المراد تعديله
    public int Id { get; set; }

    // ============= 1. البيانات الأساسية =============
    [Required(ErrorMessage = "الاسم الكامل مطلوب")]
    [Display(Name = "الاسم الكامل")]
    public string FullName { get; set; } = string.Empty;

    [Display(Name = "الرقم القومي")]
    public string? NationalId { get; set; }

    [Display(Name = "تاريخ الميلاد")]
    public DateTime DateOfBirth { get; set; }

    [Display(Name = "الجنس")]
    public string? Gender { get; set; }

    [Display(Name = "رقم الهاتف")]
    public string? PhoneNumber { get; set; }

    [Display(Name = "البريد الشخصي")]
    [EmailAddress(ErrorMessage = "صيغة البريد الإلكتروني غير صحيحة")]
    public string? PersonalEmail { get; set; }

    [Display(Name = "العنوان")]
    public string? Address { get; set; }

    // ============= 2. البيانات الوظيفية =============
    [Display(Name = "الكود الوظيفي")]
    public string? EmployeeCode { get; set; }

    [Display(Name = "تاريخ التعيين")]
    public DateTime HireDate { get; set; }

    [Required(ErrorMessage = "يجب اختيار الإدارة")]
    [Display(Name = "الإدارة")]
    public int? DepartmentId { get; set; }

    [Required(ErrorMessage = "يجب اختيار المسمى الوظيفي")]
    [Display(Name = "المسمى الوظيفي")]
    public int? JobTitleId { get; set; }

    [Display(Name = "حالة الموظف")]
    public bool IsActive { get; set; }

    [Display(Name = "الرقم التأميني")]
    public string? SocialInsuranceNumber { get; set; }


    // ============= 3. البيانات المالية (الاستحقاقات والاستقطاعات) =============
    [Required(ErrorMessage = "الأجر الأساسي مطلوب")]
    [Display(Name = "الأجر الأساسي")]
    public decimal BasicSalary { get; set; }

    [Display(Name = "بدل السكن")]
    public decimal HousingAllowance { get; set; }

    [Display(Name = "بدل الانتقال")]
    public decimal TransportationAllowance { get; set; }

    [Display(Name = "بدلات أخرى")]
    public decimal OtherAllowances { get; set; }

    [Display(Name = "خصم تأمينات اجتماعية")]
    public decimal SocialInsuranceDeduction { get; set; }

    [Display(Name = "خصم ضرائب")]
    public decimal TaxDeduction { get; set; }

    [Display(Name = "خصومات أخرى")]
    public decimal OtherDeductions { get; set; }

    [Display(Name = "قسط اجازة بدون مرتب")]
    public decimal UnpaidLeaveInstallment { get; set; }

    [Display(Name = "قسط مدة سابقة")]
    public decimal PreviousPeriodInstallment { get; set; }

    [Display(Name = "قسط استبدال")]
    public decimal ReplacementInstallment { get; set; }

    [Display(Name = "استقطاع لحساب الإيرادات")]
    public decimal RevenueDeduction { get; set; }

    [Display(Name = "استقطاع لحساب دائنون")]
    public decimal CreditorsDeduction { get; set; }


    // ============= 4. التطوير والتقييم =============
    [Display(Name = "آخر تقرير كفاءة")]
    public string? LastPerformanceReport { get; set; }

    [Display(Name = "الدورات التدريبية")]
    public string? TrainingCourses { get; set; }

    [Display(Name = "أهم الإنجازات")]
    public string? Achievements { get; set; }

    [Display(Name = "شكر وتقدير")]
    public string? AppreciationNotes { get; set; }

    [Display(Name = "الوظائف السابقة")]
    public string? PreviousJobs { get; set; }


    // ============= 5. المرفقات =============

    [Display(Name = "إضافة مرفقات جديدة")]
    public List<IFormFile> Attachments { get; set; } = new List<IFormFile>();

    // هذه القائمة لعرض المرفقات الموجودة بالفعل، وليست للإدخال من الفورم
    public List<EmployeeAttachment> CurrentAttachments { get; set; } = new List<EmployeeAttachment>();
  }
}

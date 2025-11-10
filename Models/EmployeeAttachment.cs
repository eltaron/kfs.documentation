using System;
using System.ComponentModel.DataAnnotations;

namespace AspnetCoreMvcFull.Models
{
    public class EmployeeAttachment
    {
        public int Id { get; set; }

        // --- Foreign Key للربط مع الموظف ---
        public int EmployeeId { get; set; }
        public virtual Employee? Employee { get; set; }

        [Required]
        public string FileName { get; set; } // اسم الملف الأصلي الذي رفعه المستخدم (e.g., "MyCV.pdf")

        [Required]
        public string StoredFileName { get; set; } // الاسم الفعلي للملف المخزن على السيرفر (e.g., a unique GUID)

        public string? ContentType { get; set; } // نوع الملف (e.g., "application/pdf", "image/jpeg")

        public string? Description { get; set; } // وصف للملف (e.g., "شهادة تخرج", "صورة بطاقة الرقم القومي")

        public DateTime UploadDate { get; set; } = DateTime.Now;
    }
}

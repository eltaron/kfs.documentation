using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AspnetCoreMvcFull.ViewModels
{
  public class EditUserViewModel
  {
    public string Id { get; set; } = string.Empty;

    [Required(ErrorMessage = "اسم المستخدم مطلوب")]
    [Display(Name = "اسم المستخدم")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
    [EmailAddress]
    [Display(Name = "البريد الإلكتروني")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "كلمة المرور الجديدة")]
    [DataType(DataType.Password)]
    public string? NewPassword { get; set; }

    // ====== قسم إدارة الصلاحيات ======

    // قائمة بكل الأدوار المتاحة في النظام لعرضها في dropdown/checkboxes
    public List<SelectListItem> AllRoles { get; set; } = new();

    // قائمة بأسماء الأدوار المحددة حالياً لهذا المستخدم
    public List<string> SelectedRoles { get; set; } = new();
  }
}

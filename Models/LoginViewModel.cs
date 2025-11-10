using System.ComponentModel.DataAnnotations;

namespace AspnetCoreMvcFull.Models
{
  public class LoginViewModel
  {
    [Required(ErrorMessage = "البريد الإلكتروني أو اسم المستخدم مطلوب")]
    [Display(Name = "البريد الإلكتروني أو اسم المستخدم")]
    public string EmailOrUsername { get; set; }

    [Required(ErrorMessage = "كلمة المرور مطلوبة")]
    [DataType(DataType.Password)]
    [Display(Name = "كلمة المرور")]
    public string Password { get; set; }

    public bool RememberMe { get; set; }
  }
}

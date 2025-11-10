using AspnetCoreMvcFull.Models;
using System.Collections.Generic;

namespace AspnetCoreMvcFull.ViewModels
{
  public class UserProfileViewModel
  {
    // بيانات من IdentityUser (تتوفر لكل المستخدمين)
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public IEnumerable<string> Roles { get; set; } = new List<string>();

    // بيانات من Employee (تتوفر للموظفين فقط، وقد تكون null)
    public Employee? EmployeeProfile { get; set; }
  }
}

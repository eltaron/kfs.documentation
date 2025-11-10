namespace AspnetCoreMvcFull.Models;

// يمثل المسميات الوظيفية (مثل: مهندس برمجيات، محاسب، مدير موارد بشرية)
public class JobTitle
{
  public int Id { get; set; }
  public required string Name { get; set; }
  public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
}

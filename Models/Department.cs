namespace AspnetCoreMvcFull.Models;

// يمثل الإدارات داخل الشركة (مثل: موارد بشرية، مالية، تقنية معلومات)
public class Department
{
  public int Id { get; set; }
  public required string Name { get; set; }
  public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
}

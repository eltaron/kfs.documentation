using AspnetCoreMvcFull.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AspnetCoreMvcFull.Data
{
  public class ApplicationDbContext : IdentityDbContext
  {
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // ======== هذا هو الجزء الذي ستضيفه ========
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
      base.OnModelCreating(modelBuilder); // Keep this line

      // This line explicitly tells EF Core that the table for the
      // EmployeeAttachment entity is named "EmployeeAttachment" (singular).
      modelBuilder.Entity<EmployeeAttachment>()
          .ToTable("EmployeeAttachment");
    }
    // ===========================================

    public DbSet<Employee> Employees { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<JobTitle> JobTitles { get; set; }
    public DbSet<Request> Requests { get; set; }
    public DbSet<RequestType> RequestTypes { get; set; }
    public DbSet<SalaryDetail> SalaryDetails { get; set; }
    public DbSet<EmployeeAttachment> EmployeeAttachments { get; set; }
  }
}

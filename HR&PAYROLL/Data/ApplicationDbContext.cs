using HR_PAYROLL.Models;
using Microsoft.EntityFrameworkCore;

namespace HR_PAYROLL.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
            : base (options)
        {
            
        }

        public DbSet<Designation> Designations { get; set; }

        public DbSet<Department> Departments { get; set; }

        public DbSet<Shifts> Shifts { get; set; }
        public DbSet<HR_PAYROLL.Models.Employee> Employee { get; set; } = default!;
        public DbSet<HR_PAYROLL.Models.EmploymentType> EmploymentType { get; set; } = default!;
    }
}

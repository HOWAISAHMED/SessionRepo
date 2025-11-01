using System.ComponentModel.DataAnnotations;

namespace HR_PAYROLL.Models
{
    public class Department
    {
        [Key]
        public int Dept_Id { get; set; }

        public string Department_Name { get; set; }

        public string Description { get; set; }

        public ICollection<Designation> Designations { get; set; }
        public ICollection<Employee> Employees { get; set; }
    }
}

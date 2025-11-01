using System.ComponentModel.DataAnnotations;

namespace HR_PAYROLL.Models
{
    public class EmploymentType
    {
        [Key]
        public int EmpTypeId { get; set; }

        public string EmpType { get; set; }

        public string Description { get; set; }

        public ICollection<Employee> Employees { get; set; }

    }
}

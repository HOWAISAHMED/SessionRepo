using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR_PAYROLL.Models
{
    public class Designation
    {
        [Key]
        public int Des_Id { get; set; }

        public string Designition { get; set; }

        public string  Description { get; set; }

        [ForeignKey("Department")]
        public int? Dept_Id { get; set; }

        public Department Department { get; set; }

        public ICollection<Employee> Employees { get; set; }
    }
}

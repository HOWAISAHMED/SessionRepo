using System.ComponentModel.DataAnnotations;

namespace HR_PAYROLL.Models
{
    public class Shifts
    {
        [Key]
        public int? shift_Id { get; set; }

        public string shift_Name { get; set; }
        public ICollection<Employee> Employees { get; set; }
    }
}

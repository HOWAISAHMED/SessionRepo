using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HR_PAYROLL.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }

        public string FullName  { get; set; }

        public string Gender { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }

        public DateTime? DOB { get; set; }

        public DateTime Date_of_Joining { get; set; } = DateTime.Now;



        public int Dept_Id { get; set; }

        [ForeignKey("Dept_Id")]
        public Department Departments { get; set; }

  
        public int Des_Id { get; set; }
        [ForeignKey("Des_Id")]
        public Designation Designations { get; set; }



        public int EmpTypeId { get; set; }

        [ForeignKey("EmpTypeId")]
        public EmploymentType EmploymentTypes { get; set; }

        public int? shift_Id { get; set; }

        [ForeignKey("shift_Id")]
        public Shifts  Shifts { get; set; }


        public bool IsActive { get; set; }

        public string Address { get; set; }

    }
}

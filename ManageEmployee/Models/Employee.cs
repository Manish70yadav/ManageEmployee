using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ManageEmployee.Models
{
    public class Employee
    {
        [Key]
        [DisplayName("ID")]
        public int Emp_Id { get; set; }

        [Required]
        [MaxLength(200)]
        [DisplayName("Name")]
        public String Emp_Name { get; set; }

        [Required]
        [DisplayName("Age")]
        public int Emp_Age { get; set; }

        [Required]
        [DisplayName("Gender")]
        public String Emp_Gender { get; set; }

        [Required]
        [DisplayName("DOJ")]
        public DateTime DOJ { get; set; }

        [Required]
        [DisplayName("Designation")]
        public String Designation { get; set; }

        [Required]
        public int salary { get; set; }

    }
}

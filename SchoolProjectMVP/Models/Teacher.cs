using System.ComponentModel.DataAnnotations;

namespace SchoolProjectMVP.Models
{
    public class Teacher
    {
        [Key]
        public int TeacherId { get; set; }

        [Required]
        public string Name { get; set; }  // 

        [DataType(DataType.Date)]
        public DateTime HireDate { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Salary must be non-negative.")]
        public double Salary { get; set; }
    }
}

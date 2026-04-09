using System.ComponentModel.DataAnnotations;

namespace CrudOperation.Models
{
    public class Student
    {
        [Key]
        [Required]
        [Display(Name="Student ID")]
        public int StudentId { get; set; }
        [Required]
        [Display(Name="Student Name")]
        public string Name { get; set; }
        public string Email { get; set; }
        public string Course { get; set; }
        [Display(Name="Enrollment Date")]
        public DateTime EnrollmentDate { get; set; }
    }
}

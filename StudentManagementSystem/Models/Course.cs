using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagementSystem.Models
{
    public class Course
    {
        [Key]
        [DisplayName("Course Id")]
        public int CourseId { get; set; }
        [Required]
        [DisplayName("Course Name")]
        public string CourseName { get; set; }
        [Required]
        [DisplayName("Course Duration")]
        public string CourseDuration { get; set; }
        [Required]
        [DisplayName("Course Fee")]
        public string CourseFee { get; set; }

        public ICollection<Student>? Students { get; set; }

        public int DepartmentId { get; set; }
        [ForeignKey("DepartmentId")]
        public Department? Department { get; set; }
    }
}

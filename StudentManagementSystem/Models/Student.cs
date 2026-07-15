using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagementSystem.Models
{
    public class Student
    {
        [Key]
        [DisplayName("Student Id")]
        public int StudentId { get; set; }

        [Required]
        [StringLength(100)]
        [DisplayName("Full Name")]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        [DisplayName("Email Address")]
        public string Email { get; set; }

        [Required]
        public string Gender { get; set; }

        [Required]
        [DisplayName("Date of Birth")]
        public DateTime DateOfBirth { get; set; }

        [Required]
        public string Phone { get; set; }

        [Required]
        public string Address { get; set; }

        public int DepartmentId { get; set; }
        [ForeignKey("DepartmentId")]
        public Department? Department { get; set; }


        public int CourseId { get; set; }
        [ForeignKey("CourseId")]
        public Course? Course { get; set; }
        public ICollection<Fee>? Fee { get; set; }
        public ICollection<Result>? Results { get; set; } = new List<Result>();
        public ICollection<Attendance>? Attendances { get; set; }
    }
}

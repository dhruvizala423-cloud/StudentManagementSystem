using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagementSystem.Models
{
    public class Result
    {
        [Key]
        public int ResultId { get; set; }


        public int StudentId { get; set; }

        [ForeignKey("StudentId")]
        public Student? Student { get; set; }


        public int CourseId { get; set; }

        [ForeignKey("CourseId")]
        public Course? Course { get; set; }


        public int MarksId { get; set; }

        [ForeignKey("MarksId")]
        public Marks? Marks { get; set; }

        [Required]
        public string Grade { get; set; }
    }
}

using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagementSystem.Models
{
    public class Marks
    {
        [Key]
        [DisplayName("Marks Id")]
        public int MarksId { get; set; }
        [Required]
        public string Exam { get; set; }


        public int StudentId { get; set; }
        [ForeignKey("StudentId")]
        public Student? Student { get; set; }
    }
}

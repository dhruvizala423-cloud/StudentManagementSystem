using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagementSystem.Models
{
    public class Teacher
    {
        [Key]
        [DisplayName("Teacher Id")]
        public int TeacherId { get; set; }

        [Required]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Phone { get; set; }

        public string Subject { get; set; }
        [Column(TypeName = "decimal(18,2)")]

        public decimal Salary { get; set; }
    }
}

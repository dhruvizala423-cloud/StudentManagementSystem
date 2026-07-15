using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagementSystem.Models
{
    public class Fee
    {
        [Key]
        [DisplayName("Fee Id")]
        public int FeeId { get; set; }
        [Required]
        public int Year { get; set; }
        public string Month { get; set; }
        [DisplayName("Fee Date")]
        public DateOnly FeeDate { get; set; }
        [Required]
        [DisplayName("Fee Head")]
        public string FeeHead { get; set; }
        [Required]
        public int Amount { get; set; }
        public int StudentId { get; set; }
        [ForeignKey("StudentId")]
        public Student? Student { get; set; }
    }
}

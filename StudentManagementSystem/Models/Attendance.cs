using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Models
{
    public class Attendance
    {
        [Key]
        public int AttendanceId { get; set; }

        public int StudentId { get; set; }

        public Student? Student { get; set; }

        public DateTime Date { get; set; }

        public bool IsPresent { get; set; }
    }
}

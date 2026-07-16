using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.ViewModel
{
    public class ChangePasswordViewModel
    {
        [EmailAddress(ErrorMessage = "Please Enter Correct Email Id")]
        [DisplayName("Email Id")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Please Enter Corrent Password")]
        [DataType(DataType.Password)]
        [DisplayName("Current Password")]
        public string CurrentPassword { get; set; }

        [Required(ErrorMessage = "Please Enter New Password")]
        [StringLength(40, MinimumLength = 8, ErrorMessage = "Password must be between 8 and 40 characters long")]
        [Compare("ConfirmPassword", ErrorMessage = "Password does not match")]
        [DataType(DataType.Password)]
        [DisplayName("New Password")]
        public string NewPassword { get; set; }
        [Required(ErrorMessage = "Please Enter Confirm Password ")]

        [DataType(DataType.Password)]
        [DisplayName("Confirm New Password")]
        public string ConfirmPassword { get; set; }
    }
}

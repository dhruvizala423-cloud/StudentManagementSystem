using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.ViewModel
{
    public class ResetPasswordViewModel
    {

        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password, ErrorMessage = "Invalid password format.")]

        public string Password { get; set; }

        [Required(ErrorMessage = "Please confirem your Password.")]
        [Compare("Password", ErrorMessage = "Password and confirm password mut match..")]
        [DataType(DataType.Password, ErrorMessage = "Invalid password format..")]
        [DisplayName("Confirm Password")]
        public string ConfirmPassword { get; set; }

        public string Token { get; set; }
    }
}

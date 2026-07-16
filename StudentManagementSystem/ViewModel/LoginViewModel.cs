using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.ViewModel
{
    public class LoginViewModel
    {
        [EmailAddress(ErrorMessage = "Please Enter Courrect Email Address")]
        [DisplayName("Email Id")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Please Enter Password")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [DisplayName("Remember Me")]
        public bool RememberMe { get; set; }
    }
}

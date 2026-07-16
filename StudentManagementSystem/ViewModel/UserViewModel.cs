using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.ViewModel
{
    public class UserViewModel
    {
        [Required]
     
        [EmailAddress(ErrorMessage = "Please Enter Courrect Email Address")]
        [DisplayName("Email Id")]
        public string EmailId { get; set; }
        
      
        [Required(ErrorMessage = "Please Enter Password")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [DisplayName("Remember Me")]
        public bool RememberMe { get; set; }


        [Required]
        public string Role { get; set; }
    }
}

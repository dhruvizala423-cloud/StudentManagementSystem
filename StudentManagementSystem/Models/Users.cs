using Microsoft.AspNetCore.Identity;

namespace StudentManagementSystem.Models
{
    public class Users : IdentityUser
    {
        //public string Name { get; set; }
        public string Name { get; internal set; }
    }
}

using Microsoft.AspNetCore.Identity;

namespace EmployeeManangment.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
    }
}
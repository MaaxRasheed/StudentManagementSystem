using Microsoft.AspNetCore.Identity;

namespace StudentManagementSystem.Models.Data
{
    public class ApplicationUser : IdentityUser
        {
            // Add any additional properties for the user, if required
            public string FullName { get; set; }
        }
    }
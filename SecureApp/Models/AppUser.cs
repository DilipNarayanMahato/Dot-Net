using Microsoft.AspNetCore.Identity;
using System;

namespace SecureApp.Models
{
    public class AppUser : IdentityUser
    {
        public DateTime DateOfBirth { get; set; }
    }
}

using System;

namespace DSAFinalProject.BL
{
    public class User
    {
        public int UserID { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public string UserType { get; set; } 
        public string ProfilePicture { get; set; } 
        public DateTime CreatedAt { get; set; } 

        public User() { }

       
    }
}
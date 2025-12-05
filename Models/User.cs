using System.ComponentModel.DataAnnotations.Schema;

namespace future.Models
{
       public class User
    {
        public int Id { get; set; }

        // User credentials
        public string Email { get; set; }
        public string Password { get; set; }

        // Role as enum
        public Role Role { get; set; }

        public int OrgId { get; set; }

        //[ForeignKey("OrgId")]  
        //public Organization Organization { get; set; }

        // JWT tokens
        public string Token { get; set; }
        public string RefreshToken { get; set; }

        // Timestamp
        public DateTime CreatedAt { get; set; }
    }

    // Enum for user roles
    public enum Role
    {
        Employee = 0,
        Manager = 1,
        Admin = 2
    }

    // Organization model
    //public class Organization
    //{
    //    public int Id { get; set; }
    //    public string Name { get; set; }

      
    //}
}

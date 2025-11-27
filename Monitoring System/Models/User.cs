using System.ComponentModel.DataAnnotations;

namespace MonitoringSystem.Models
{
    // ✅ Role enum with 3 roles
    public enum Role
    {
        Admin = 1,
        Student = 2,
        Company = 3
    }

    // ✅ User model
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Username { get; set; }

        [Required]
        [StringLength(100)]
        public string Password { get; set; }

        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(100)]
        public string Email { get; set; }

        [Required]
        public Role Role { get; set; }  // ✅ Enum type
    }
}

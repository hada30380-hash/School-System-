using System.ComponentModel.DataAnnotations;

namespace LAB100.Models
{
    public class AppUser
    {
        [Key]
        public int AppUserId { get; set; }

        [Required, MaxLength(100)]
        public string UserName { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string Role { get; set; } = "User";

        public string? Image { get; set; }
    }
}

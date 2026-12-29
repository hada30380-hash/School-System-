using System.ComponentModel.DataAnnotations;

namespace LAB100.Models
{
    public class LoginViewModel
    {
        [Required, MaxLength(100)]
        public string UserName { get; set; } = string.Empty;

        [Required, DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}

using System.ComponentModel.DataAnnotations;

namespace LAB100.Models
{
    public class Department
    {
        [Key]
        public int department_id { get; set; }

        [Required, MaxLength(100)]
        public string department_name { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? office_location { get; set; }

        public ICollection<Student> Students { get; set; } = new List<Student>();

        public ICollection<Teacher> Teachers { get; set; } = new List<Teacher>();
    }
}

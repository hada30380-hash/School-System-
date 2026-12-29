using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LAB100.Models
{
    public class Student
    {
        [Key]
        public int student_id { get; set; }

        [Required, MaxLength(100)]
        public string name { get; set; } = string.Empty;

        [Required, MaxLength(10)]
        public string gender { get; set; } = "Male";

        [DataType(DataType.Date)]
        public DateOnly date_of_birth { get; set; } = new(2005, 1, 1);

        [MaxLength(20)]
        public string? phone { get; set; }

        [MaxLength(250)]
        public string? address { get; set; }

        public string? image { get; set; }

        [Required]
        public int department_id { get; set; }
        [ForeignKey(nameof(department_id))]
        public Department? Department { get; set; }
    }
}

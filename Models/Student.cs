using System.ComponentModel.DataAnnotations;

namespace mvccoreaug32.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage ="plese enter your name")]
        public string? Name { get; set; }

        [Range(18, 100, ErrorMessage = "age must be between 18 and 100")]
        public int Age { get; set; }

        [Required(ErrorMessage = "please enter your email")]
        public string? Email { get; set; }
    }
}

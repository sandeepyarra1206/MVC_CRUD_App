using System.ComponentModel.DataAnnotations;

namespace StudentApp116.Models
{
    public class StudentApp
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string? Name { get; set; }
        [Required]
        public int Age { get; set; }
        [Required(ErrorMessage = "Please select gender")]
        public string? Gender { get; set; }


      
    }
}

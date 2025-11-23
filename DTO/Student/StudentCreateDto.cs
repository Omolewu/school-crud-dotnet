using System.ComponentModel.DataAnnotations;
using school.Model;

namespace school.DTO.Student
{
      public class StudentCreateDto
    {
    
        [Required(ErrorMessage = "Your Name is required")]
        [StringLength(1000, ErrorMessage = "The Excepable Character is 1000")]
        public required string Name { get; set; } = string.Empty;
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Must be a valid integer")]
        public int HostelId { get; set; }
         [Required]
         [Range(1, int.MaxValue, ErrorMessage ="Must be a valid integer" )]
         public int Age { get; set; }

     

    }
}
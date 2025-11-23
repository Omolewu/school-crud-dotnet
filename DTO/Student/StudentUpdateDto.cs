using System.ComponentModel.DataAnnotations;

namespace school.DTO.Student
{
    /// <summary>
    /// Student Update Dto Class
    /// </summary>

   public class StudentUpdateDto
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Your Name is required")]
        [StringLength(1000, ErrorMessage = "The Excepable Character is 1000")]
        public required string Name { get; set; } = string.Empty;
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Must be a valid integer")]
        public int HostelId { get; set; }
         [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Must be a valid age")]
        public int Age { get; set; }
         public DateTime UpdatedAt { get; set;  }

    }
}
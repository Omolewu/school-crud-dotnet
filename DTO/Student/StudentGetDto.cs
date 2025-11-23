using System.ComponentModel.DataAnnotations;

namespace school.DTO.Student
{
   public  class StudentGetDto
    {
        public int Id { get; set; }
        public required string Name { get; set; } = string.Empty;
        public int HostelId { get; set; }
        public int Age { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}

namespace school.Model
{
    public class Hostel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int OwnerName { get; set; }
        public ICollection<AmenityHostel> AmenitiesHostels { get; set; } = new List<AmenityHostel>();
        public ICollection<Student> students { get; set; } = new List<Student>();
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}

namespace school.Model
{
    public class Amenity
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ICollection<AmenityHostel> AmenitiesHostels { get; set; } = new List<AmenityHostel>();
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
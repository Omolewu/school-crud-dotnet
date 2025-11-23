
namespace school.Model
{
    public class AmenityHostel
    {
        public int Id { get; set; }
        public int HostelId { get; set; }
        public Hostel? Hostel { get; set; }
        public int AmenityId { get; set; }
        public Amenity? Amenity { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace school.Model
{
    public class Student
    {
       public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int HostelId { get; set; }
        public Hostel? Hostel { get; set; }
        public int Age { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

    }
}
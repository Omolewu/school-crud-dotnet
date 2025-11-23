using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using school.Model;

namespace school.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        { }
       public DbSet<Hostel> Hostels { get; set; }
       public DbSet<Student> Students { get; set; }
       public DbSet<AmenityHostel> AmenityHostels { get; set; } 
       public DbSet<Amenity> Amenities { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
             base.OnModelCreating(modelBuilder);
     }
        
    }
}
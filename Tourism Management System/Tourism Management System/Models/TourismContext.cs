using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Tourism_Management_System.Models
{
    public class TourismContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<TravelAgency> TravelAgencies { get; set; }
        public DbSet<TourPackage> TourPackages { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("need to fill later");
        }
    }
}
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using TourManagementSystem.Models;

namespace TourManagementSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<TourPackage> TourPackages { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Booking> Bookings { get; set; }
    }
}

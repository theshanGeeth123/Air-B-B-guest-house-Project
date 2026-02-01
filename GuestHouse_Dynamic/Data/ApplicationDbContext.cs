using Microsoft.EntityFrameworkCore;
using GuestHouse_Dynamic.Models;
using System.Collections.Generic;

namespace GuestHouse_Dynamic.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // This line tells the database: "Create a table called Properties based on my Model"
        public DbSet<PropertyListing> Properties { get; set; }
    }
}
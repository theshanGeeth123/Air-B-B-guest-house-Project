using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using GuestHouse_Dynamic.Models;

namespace GuestHouse_Dynamic.Data
{
    // We change 'DbContext' to 'IdentityDbContext' to add User security features
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<PropertyListing> Properties { get; set; }

        public DbSet<GuestMessage> GuestMessages { get; set; }
    }
}
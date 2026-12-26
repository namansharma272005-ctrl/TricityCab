
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TricityCab.Models;

// Give our Route model a unique alias
using CabRoute = TricityCab.Models.Route;

namespace TricityCab.Data
{
    public class ApplicationDbContext
        : IdentityDbContext<ApplicationUser>
    {
        public DbSet<Booking> Bookings { get; set; } = null!;
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Routes table
        public DbSet<CabRoute> Routes { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<CabRoute>()
                .Property(r => r.OneWayFare)
                .HasPrecision(10, 2);

            builder.Entity<CabRoute>()
                .HasIndex(r => new { r.Origin, r.Destination })
                .IsUnique();
        }
    }
}

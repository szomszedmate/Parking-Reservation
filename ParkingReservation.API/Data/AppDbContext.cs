using Microsoft.EntityFrameworkCore;

namespace ParkingReservation.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<ParkingSpot> ParkingSpots => Set<ParkingSpot>();
        public DbSet<Reservation> Reservations => Set<Reservation>();
        public DbSet<AuthorizedRequester> AuthorizedRequesters => Set<AuthorizedRequester>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ParkingSpot>()
                .HasIndex(s => s.Code)
                .IsUnique();

            modelBuilder.Entity<Reservation>()
                .Property(r => r.Status)
                .HasConversion<string>();
        }
    }
}

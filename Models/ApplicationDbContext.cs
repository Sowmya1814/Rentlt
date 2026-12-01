
using Microsoft.EntityFrameworkCore;

namespace RentIt.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<Booking>()
    .ToTable("Bookings", table =>
        table.HasTrigger("trg_ValidateBookingDates"));

    modelBuilder.Entity<EquipmentFavorite>()
        .HasKey(ef => new { ef.ApplicationUserId, ef.EquipmentId });

    modelBuilder.Entity<EquipmentFavorite>()
        .HasOne(ef => ef.ApplicationUser)
        .WithMany(u => u.EquipmentFavorites)
        .HasForeignKey(ef => ef.ApplicationUserId);

    modelBuilder.Entity<EquipmentFavorite>()
        .HasOne(ef => ef.Equipment)
        .WithMany(e => e.EquipmentFavorites)
        .HasForeignKey(ef => ef.EquipmentId);
}

        public DbSet<Category> Categories { get; set; }
        public DbSet<Equipment> Equipments { get; set; }
        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Availability> Availabilities { get; set; }
        public DbSet<Deposit> Deposits { get; set; }
        public DbSet<EquipmentFavorite> EquipmentFavorites { get; set; }

    }
}


using ListingService.Models;
using Microsoft.EntityFrameworkCore;

namespace ListingService.Data
{
    public class ListingServiceDbContext : DbContext
    {
        public ListingServiceDbContext(
            DbContextOptions<ListingServiceDbContext> options)
            : base(options)
        {
        }

        public DbSet<Equipment> Equipments { get; set; }
    }
}

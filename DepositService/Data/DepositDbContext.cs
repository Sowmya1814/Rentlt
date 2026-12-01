
using Microsoft.EntityFrameworkCore;
using DepositService.Models;

namespace DepositService.Data
{
    public class DepositDbContext : DbContext
    {
        public DepositDbContext(
            DbContextOptions<DepositDbContext> options)
            : base(options)
        {
        }

        public DbSet<Deposit> Deposits { get; set; }
    }
}

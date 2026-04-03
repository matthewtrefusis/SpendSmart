using Microsoft.EntityFrameworkCore;

namespace SpendSmart.Models
{
    public class SpendSmartDbContext : DbContext
    {
        public DbSet<Expense> Expenses { get; set; }
        public DbSet<Income> Income { get; set; }

        public SpendSmartDbContext(DbContextOptions<SpendSmartDbContext> options)
            :base(options)
        {
            
        }
    }
}

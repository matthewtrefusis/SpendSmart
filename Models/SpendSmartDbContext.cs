using Microsoft.EntityFrameworkCore;

namespace SpendSmart.Models
{
    public class SpendSmartDbContext : DbContext
    {
        public DbSet<Expense> Expenses { get; set; }
        public DbSet<Income> Income { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<MonthlyBudget> MonthlyBudgets { get; set; }
        public DbSet<RecurringTransaction> RecurringTransactions { get; set; }

        public SpendSmartDbContext(DbContextOptions<SpendSmartDbContext> options)
            :base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>()
                .HasIndex(category => new { category.Name, category.Type })
                .IsUnique();

            modelBuilder.Entity<Expense>()
                .HasOne(expense => expense.Category)
                .WithMany()
                .HasForeignKey(expense => expense.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Income>()
                .HasOne(income => income.Category)
                .WithMany()
                .HasForeignKey(income => income.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<MonthlyBudget>()
                .HasOne(budget => budget.Category)
                .WithMany()
                .HasForeignKey(budget => budget.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<RecurringTransaction>()
                .HasOne(transaction => transaction.Category)
                .WithMany()
                .HasForeignKey(transaction => transaction.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}

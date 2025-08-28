using DepositCalculator.Domain.Data;
using Microsoft.EntityFrameworkCore;

namespace DepositCalculator.Infrastructure.Database
{
    public class DepositCalculatorDbContext : DbContext
    {
        public DepositCalculatorDbContext(DbContextOptions<DepositCalculatorDbContext> options) : base(options) { }

        public DbSet<Currency> Currencies { get; set; }
        public DbSet<InterestPaymentMethod> InterestPaymentMethods { get; set; }
        public DbSet<LimitSettings> LimitSettings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Currency>()
                .HasKey(c => c.Id);

            modelBuilder.Entity<InterestPaymentMethod>()
                .HasKey(i => i.Id);

            modelBuilder.Entity<LimitSettings>()
                .HasKey(l => l.Id);

            modelBuilder.Entity<Currency>()
            .HasOne(o => o.LimitSetting)
            .WithOne(u => u.Currency)
            .HasForeignKey<LimitSettings>(l => l.CurrecyId);
        }
    }
}

using DepositCalculator.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

public class DepositCalculatorDbContextFactory : IDesignTimeDbContextFactory<DepositCalculatorDbContext>
{
    public DepositCalculatorDbContext CreateDbContext(string[] args)
    {
        var options = BuildOptions();
        return new DepositCalculatorDbContext(options);
    }

    public static DbContextOptions<DepositCalculatorDbContext> BuildOptions()
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var optionsBuilder = new DbContextOptionsBuilder<DepositCalculatorDbContext>();
        optionsBuilder.UseSqlServer(config.GetConnectionString("DefaultConnection"));

        return optionsBuilder.Options;
    }
}

using DepositCalculator.App.InitialDataLoading;
using DepositCalculator.App.SQLServerRepository;
using DepositCalculator.Domain.Data;
using DepositCalculator.Domain.Interfaces;
using DepositCalculator.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer.Infrastructure.Internal;
using Microsoft.Extensions.DependencyInjection;

namespace DepositCalculator
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            var services = new ServiceCollection();

            services.AddDbContext<DepositCalculatorDbContext>(options =>
            {
                var builtOptions = DepositCalculatorDbContextFactory.BuildOptions();
                options.UseSqlServer(builtOptions.Extensions
                    .OfType<SqlServerOptionsExtension>()
                    .FirstOrDefault().ConnectionString);
            });

            services.AddTransient<IGenericRepository<Currency>, SQLServerCurrencyRepository>();
            services.AddTransient<IGenericRepository<InterestPaymentMethod>, SQLServerInterestPaymentMethodRepository>();
            services.AddTransient<ILimitSettingsRepository, SQLServerLimitSettingsRepository>();

            services.AddTransient<IInitialDataLoading, InitialDataLoadingService>();

            services.AddTransient<DepositCalculatorForm>();

            var serviceProvider = services.BuildServiceProvider();

            Application.Run(serviceProvider.GetRequiredService<DepositCalculatorForm>());
        }
    }
}
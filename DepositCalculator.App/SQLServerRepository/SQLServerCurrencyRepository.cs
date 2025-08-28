using DepositCalculator.Domain.Data;
using DepositCalculator.Domain.Interfaces;
using DepositCalculator.Infrastructure.Database;

namespace DepositCalculator.App.SQLServerRepository
{
    public class SQLServerCurrencyRepository : IGenericRepository<Currency>
    {
        private readonly DepositCalculatorDbContext _context;

        public SQLServerCurrencyRepository(DepositCalculatorDbContext dbContext)
        {
            _context = dbContext;
        }
        public List<Currency> GetAll() => _context.Currencies.ToList();
    }
}

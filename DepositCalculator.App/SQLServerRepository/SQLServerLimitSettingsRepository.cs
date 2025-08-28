using DepositCalculator.Domain.Data;
using DepositCalculator.Domain.Interfaces;
using DepositCalculator.Infrastructure.Database;

namespace DepositCalculator.App.SQLServerRepository
{
    public class SQLServerLimitSettingsRepository : ILimitSettingsRepository
    {
        private readonly DepositCalculatorDbContext _context;

        public SQLServerLimitSettingsRepository(DepositCalculatorDbContext context)
        {
            _context = context;
        }
        public LimitSettings GetLimitSetting(int currencyId) => _context.LimitSettings.Where(l => l.CurrecyId == currencyId).FirstOrDefault();
    }
}

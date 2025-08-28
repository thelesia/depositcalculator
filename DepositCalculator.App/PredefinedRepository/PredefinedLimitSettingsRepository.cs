using DepositCalculator.Domain.Data;
using DepositCalculator.Domain.Interfaces;

namespace DepositCalculator.App.PredefinedRepository
{
    public class PredefinedLimitSettingsRepository : ILimitSettingsRepository
    {
        private List<LimitSettings> _limitSettings;

        public PredefinedLimitSettingsRepository()
        {
            _limitSettings = new List<LimitSettings>()
            {
                new LimitSettings() { Id = 1, CurrecyId = 1,  MinAmout = 5, MaxAmount = 100000, MinMonthsCount = 1, MaxMonthsCount = 36, InterestRate = 12},
                new LimitSettings() { Id = 2, CurrecyId = 2,  MinAmout = 50, MaxAmount = 50000, MinMonthsCount = 3, MaxMonthsCount = 36, InterestRate = 3},
                new LimitSettings() { Id = 3, CurrecyId = 3,  MinAmout = 10, MaxAmount = 10000, MinMonthsCount = 3, MaxMonthsCount = 36, InterestRate = 5}
            };
        }
        public LimitSettings GetLimitSetting(int currencyId) => _limitSettings.Where(c => c.CurrecyId == currencyId).FirstOrDefault();
    }
}

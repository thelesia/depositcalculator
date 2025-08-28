using DepositCalculator.Domain.Data;

namespace DepositCalculator.Domain.Interfaces
{
    public interface ILimitSettingsRepository
    {
        LimitSettings GetLimitSetting(int currencyId);
    }
}

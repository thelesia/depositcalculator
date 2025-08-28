using DepositCalculator.Domain.Data;
using DepositCalculator.Domain.Settings;

namespace DepositCalculator.Domain.Interfaces
{
    public interface IInitialDataLoading
    {
        InitialData Load();
        LimitSettings LoadCurrencyLimits(int currencyId);
    }
}

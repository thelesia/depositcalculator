using DepositCalculator.App.InitialDataLoading;
using DepositCalculator.App.Interfaces;

namespace DepositCalculator.App.Income
{
    public class MonthlyPayoutService : IExpectedIncomeService
    {
        public decimal Calculate(UserSettings userSettings)
        {
            return (userSettings.Amount /*initial amount*/ * userSettings.InterestRate)
                / (100 * 12)
                * userSettings.MonthsCount/*mouths count*/;
        }
    }
}

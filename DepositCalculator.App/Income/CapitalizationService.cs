using DepositCalculator.App.InitialDataLoading;
using DepositCalculator.App.Interfaces;

namespace DepositCalculator.App.Income
{
    public class CapitalizationService : IExpectedIncomeService
    {
        public decimal Calculate(UserSettings userSettings)
        {
            return (decimal)((double)userSettings.Amount /*initial amount*/
                * Math.Pow(
                    1 + (userSettings.InterestRate /*interest rate*// (12 /*calculation frequence*/ * 100)),
                    12/*calculation frequence*/ * (userSettings.MonthsCount / 12) /*years amount*/));
        }
    }
}

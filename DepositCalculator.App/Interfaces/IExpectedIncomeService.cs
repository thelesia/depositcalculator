using DepositCalculator.App.InitialDataLoading;

namespace DepositCalculator.App.Interfaces
{
    public interface IExpectedIncomeService
    {
        decimal Calculate(UserSettings limitSettings);
    }
}

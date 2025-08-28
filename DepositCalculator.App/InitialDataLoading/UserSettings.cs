using DepositCalculator.App.Interfaces;

namespace DepositCalculator.App.InitialDataLoading
{
    public class UserSettings
    {
        public UserSettings(int currencyId, int interestPaymentMethodId, decimal amount, int monthsCount, int interestRate)
        {
            CurrencyId = currencyId;
            InterestPaymentMethodId = interestPaymentMethodId;
            Amount = amount;
            MonthsCount = monthsCount;
            InterestRate = interestRate;
        }
        public int CurrencyId { get; }
        public int InterestPaymentMethodId { get; }
        public decimal Amount { get; }
        public int MonthsCount { get; }
        public int InterestRate { get; }

        public decimal CalculateExpectedIncome(IExpectedIncomeService expectedIncomeService)
        {
            return expectedIncomeService.Calculate(this);
        }
    }
}

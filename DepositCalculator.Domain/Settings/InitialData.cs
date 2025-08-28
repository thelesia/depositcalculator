using DepositCalculator.Domain.Data;

namespace DepositCalculator.Domain.Settings
{
    public class InitialData
    {
        public LimitSettings LimitSettings { get; set; }
        public List<InterestPaymentMethod> InterestPaymentMethods { get; set; }
        public List<Currency> Currencies { get; set; }
    }
}

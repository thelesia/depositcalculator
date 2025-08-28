using DepositCalculator.Domain.Data;
using DepositCalculator.Domain.Interfaces;

namespace DepositCalculator.App.PredefinedRepository
{
    public class PredefinedInterestPaymentMethodRepository : IGenericRepository<InterestPaymentMethod>
    {
        public List<InterestPaymentMethod> GetAll()
        {
            return new List<InterestPaymentMethod>()
            {
                new InterestPaymentMethod() { Id = 1, DisplayName = "Capitalization" },
                new InterestPaymentMethod { Id = 2, DisplayName = "Monthly payout" }
            };
        }
    }
}

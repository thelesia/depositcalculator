using DepositCalculator.Domain.Data;
using DepositCalculator.Domain.Interfaces;
using DepositCalculator.Infrastructure.Database;

namespace DepositCalculator.App.SQLServerRepository
{
    public class SQLServerInterestPaymentMethodRepository : IGenericRepository<InterestPaymentMethod>
    {
        private readonly DepositCalculatorDbContext _context;

        public SQLServerInterestPaymentMethodRepository(DepositCalculatorDbContext dbContext)
        {
            _context = dbContext;
        }
        public List<InterestPaymentMethod> GetAll() => _context.InterestPaymentMethods.ToList();
    }
}

using DepositCalculator.Domain.Data;
using DepositCalculator.Domain.Interfaces;

namespace DepositCalculator.App.PredefinedRepository
{
    public class PredefinedCurrencyRepository : IGenericRepository<Currency>
    {
        public List<Currency> GetAll()
        {
            return new List<Currency>()
            {
                new Currency() { Id = 1, Name = "Ukrainian Hryvnia", Code = "UAH" },
                new Currency() { Id = 2, Name = "US Dollar", Code = "USD" },
                new Currency() {Id = 3, Name = "Euro", Code = "EUR" }
            };
        }
    }
}

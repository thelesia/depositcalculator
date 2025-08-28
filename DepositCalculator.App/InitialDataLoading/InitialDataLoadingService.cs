using DepositCalculator.Domain.Data;
using DepositCalculator.Domain.Interfaces;
using DepositCalculator.Domain.Settings;

namespace DepositCalculator.App.InitialDataLoading
{
    public class InitialDataLoadingService : IInitialDataLoading
    {
        private readonly IGenericRepository<Currency> _currencyRepository;
        private IGenericRepository<InterestPaymentMethod> _interestPaymentMethodRepository;
        private readonly ILimitSettingsRepository _limitSettingsRepository;

        public InitialDataLoadingService(IGenericRepository<Currency> currencyRepository,
                                            IGenericRepository<InterestPaymentMethod> interestPaymentMethodRepository,
                                            ILimitSettingsRepository limitSettingsRepository)
        {
            _currencyRepository = currencyRepository;
            _interestPaymentMethodRepository = interestPaymentMethodRepository;
            _limitSettingsRepository = limitSettingsRepository;
        }
        public InitialData Load()
        {
            var intialData = new InitialData();

            intialData.InterestPaymentMethods = _interestPaymentMethodRepository.GetAll();
            intialData.Currencies = _currencyRepository.GetAll();
            intialData.LimitSettings = LoadCurrencyLimits(
                                            intialData.Currencies.FirstOrDefault().Id);

            return intialData;
        }

        public LimitSettings LoadCurrencyLimits(int currencyId)
        {
            return _limitSettingsRepository.GetLimitSetting(currencyId);
        }
    }
}

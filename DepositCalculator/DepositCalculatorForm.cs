using DepositCalculator.App.Income;
using DepositCalculator.App.InitialDataLoading;
using DepositCalculator.Domain.Data;
using DepositCalculator.Domain.Interfaces;
using DepositCalculator.Domain.Settings;

namespace DepositCalculator
{
    public partial class DepositCalculatorForm : Form
    {
        private readonly IInitialDataLoading _initialDataLoading;
        private const int indexShift = 1;
        private bool _isLoaded = false;
        private InitialData settings;

        public DepositCalculatorForm(IInitialDataLoading initialDataLoading)
        {
            _initialDataLoading = initialDataLoading;
            InitializeComponent();
        }

        private void DepositCalculatorForm_Load(object sender, EventArgs e)
        {
            settings = _initialDataLoading.Load();

            SetLimits(settings.LimitSettings);

            depositAmountCurrencyLabel.Text = settings.Currencies.FirstOrDefault().Code;
            expectedIncomeCurrencyLabel.Text = settings.Currencies.FirstOrDefault().Code;

            interestPaymentMethodComboBox.DataSource = settings.InterestPaymentMethods;
            interestPaymentMethodComboBox.DisplayMember = "DisplayName";
            interestPaymentMethodComboBox.ValueMember = "Id";

            currencyComboBox.DataSource = settings.Currencies;
            currencyComboBox.DisplayMember = "DisplayName";
            currencyComboBox.ValueMember = "Id";

            _isLoaded = true;

            CalculateFinalAmount();
        }

        private void depositAmountNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            CalculateFinalAmount();
        }
        private void depositDurationNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            CalculateFinalAmount();
        }

        private void interestPaymentMethodComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalculateFinalAmount();
        }

        private void currencyComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalculateFinalAmount();

            var selectedCurrency = (Currency)currencyComboBox.SelectedItem;
            var currencyCode = settings.Currencies[selectedCurrency.Id - indexShift].Code;

            var currencyLimits = _initialDataLoading.LoadCurrencyLimits(
                                                        settings.Currencies[selectedCurrency.Id - indexShift].Id);

            SetLimits(currencyLimits);

            depositAmountCurrencyLabel.Text = currencyCode;
            expectedIncomeCurrencyLabel.Text = currencyCode;
        }

        private void CalculateFinalAmount()
        {
            if (!_isLoaded)
                return;

            decimal finalAmount;
            var selectedCurrency = (Currency)currencyComboBox.SelectedItem;
            var selectedInterestPaymentMethod = (InterestPaymentMethod)interestPaymentMethodComboBox.SelectedItem;

            var userSettings = new UserSettings(selectedCurrency.Id,
                                                selectedInterestPaymentMethod.Id,
                                                depositAmountNumericUpDown.Value,
                                                (int)depositDurationNumericUpDown.Value,
                                                (int)interestRateNumericUpDown.Value);

            switch (userSettings.InterestPaymentMethodId)
            {
                case 1:
                    finalAmount = userSettings.CalculateExpectedIncome(new CapitalizationService());
                    break;
                case 2:
                    finalAmount = userSettings.CalculateExpectedIncome(new MonthlyPayoutService());
                    break;
                default:
                    finalAmount = 0;
                    break;
            }

            expectedIncomeNumericUpDown.Value = finalAmount;
        }

        public void SetLimits(LimitSettings limitSettings)
        {
            depositAmountNumericUpDown.Minimum = limitSettings.MinAmout;
            depositDurationNumericUpDown.Minimum = limitSettings.MinMonthsCount;

            depositAmountNumericUpDown.Maximum = limitSettings.MaxAmount;
            depositDurationNumericUpDown.Maximum = limitSettings.MaxMonthsCount;

            depositAmountNumericUpDown.Value = limitSettings.MinAmout;
            depositDurationNumericUpDown.Value = limitSettings.MinMonthsCount;
            interestRateNumericUpDown.Value = limitSettings.InterestRate;
        }
    }
}

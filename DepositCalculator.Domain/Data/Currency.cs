namespace DepositCalculator.Domain.Data
{
    public class Currency
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public int NumberCode { get; set; }
        public string DisplayName => $"{Code} - {Name}";
        public LimitSettings LimitSetting { get; set; }
    }
}

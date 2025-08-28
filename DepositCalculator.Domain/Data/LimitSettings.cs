namespace DepositCalculator.Domain.Data
{
    public class LimitSettings
    {
        public int Id { get; set; }
        public int CurrecyId { get; set; }
        public Currency Currency { get; set; }
        public decimal MinAmout { get; set; }
        public decimal MaxAmount { get; set; }
        public int MinMonthsCount { get; set; }
        public int MaxMonthsCount { get; set; }
        public int InterestRate { get; set; }
    }
}

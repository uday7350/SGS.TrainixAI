namespace SGS.Trainix.DTO
{
    public class FresherProgressSummary
    {
        public Guid UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Track { get; set; } = string.Empty;
        public int CurrentDay { get; set; }
        public int TotalDays { get; set; }
        public decimal CompletionPercent { get; set; }
        public decimal AverageScore { get; set; }
    }
}

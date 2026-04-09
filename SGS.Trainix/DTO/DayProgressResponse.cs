namespace SGS.Trainix.DTO
{
    // ─── Day Progress ─────────────────────────────────────────────────────────
    public class DayProgressResponse
    {
        public int DayNumber { get; set; }
        public string Topic { get; set; } = string.Empty;
        public bool IsUnlocked { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime? CompletedAt { get; set; }
        public decimal? BestScore { get; set; }
    }
}

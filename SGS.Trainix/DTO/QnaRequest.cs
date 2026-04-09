namespace SGS.Trainix.DTO
{
    // ─── Q&A ─────────────────────────────────────────────────────────────────
    public class QnaRequest
    {
        public string Question { get; set; } = string.Empty;
        public string Track { get; set; } = string.Empty;
        public int DayNumber { get; set; }
    }
}

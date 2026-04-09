namespace SGS.Trainix.DTO
{
    // ─── Daily Session ───────────────────────────────────────────────────────
    public class DailySessionResponse
    {
        public string WelcomeMessage { get; set; } = string.Empty;
        public int DayNumber { get; set; }
        public string Topic { get; set; } = string.Empty;
        public List<string> Subtopics { get; set; } = new();
        public string Content { get; set; } = string.Empty;
        public List<string> Resources { get; set; } = new();
        public bool QuizPassed { get; set; }
        public bool IsLastDay { get; set; }
    }
}

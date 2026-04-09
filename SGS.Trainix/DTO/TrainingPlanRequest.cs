namespace SGS.Trainix.DTO
{
    // ─── Training Plan ───────────────────────────────────────────────────────
    public class TrainingPlanRequest
    {
        public string Track { get; set; } = string.Empty;
        public int DayNumber { get; set; }
        public string Topic { get; set; } = string.Empty;
        public List<string> Subtopics { get; set; } = new();
        public string Content { get; set; } = string.Empty;
        public List<string> Resources { get; set; } = new();
    }
}

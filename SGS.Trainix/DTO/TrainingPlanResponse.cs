namespace SGS.Trainix.DTO
{
    public class TrainingPlanResponse
    {
        public Guid Id { get; set; }
        public string Track { get; set; } = string.Empty;
        public int DayNumber { get; set; }
        public string Topic { get; set; } = string.Empty;
        public List<string> Subtopics { get; set; } = new();
        public string Content { get; set; } = string.Empty;
        public List<string> Resources { get; set; } = new();
    }
}

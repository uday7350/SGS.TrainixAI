namespace SGS.Trainix.Model
{
    internal class AiPlanItem
    {
        public int DayNumber { get; set; }
        public string Topic { get; set; } = string.Empty;
        public List<string> Subtopics { get; set; } = new();
        public int EstimatedHours { get; set; }
    }
}

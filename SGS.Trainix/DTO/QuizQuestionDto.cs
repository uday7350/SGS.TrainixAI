namespace SGS.Trainix.DTO
{
    // ─── Quiz ─────────────────────────────────────────────────────────────────
    public class QuizQuestionDto
    {
        public Guid QuestionId { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public List<string> Options { get; set; } = new();
    }
}

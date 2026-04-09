namespace SGS.Trainix.DTO
{
    public class QuizReviewItem
    {
        public string QuestionText { get; set; } = string.Empty;
        public string YourAnswer { get; set; } = string.Empty;
        public string CorrectAnswer { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }
        public string Explanation { get; set; } = string.Empty;
    }
}

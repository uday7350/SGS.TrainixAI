namespace SGS.Trainix.DTO
{
    public class QuizResultResponse
    {
        public int TotalQuestions { get; set; }
        public int CorrectAnswers { get; set; }
        public decimal Score { get; set; }
        public bool Passed { get; set; }
        public string Message { get; set; } = string.Empty;
        public bool NextDayUnlocked { get; set; }
        public List<QuizReviewItem> Review { get; set; } = new();
    }
}

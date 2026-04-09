namespace SGS.Trainix.DTO
{
    public class SubmitQuizRequest
    {
        public Guid TrainingPlanId { get; set; }
        public int DayNumber { get; set; }
        public List<QuizAnswerDto> Answers { get; set; } = new();
    }
}

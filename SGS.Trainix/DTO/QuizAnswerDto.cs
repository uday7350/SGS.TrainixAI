namespace SGS.Trainix.DTO
{
    public class QuizAnswerDto
    {
        public Guid QuestionId { get; set; }
        public string SelectedAnswer { get; set; } = string.Empty;
    }
}

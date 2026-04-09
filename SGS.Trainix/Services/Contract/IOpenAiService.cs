namespace SGS.Trainix.Services.Contract
{
    // ── OpenAI service abstraction ─────────────────────────────────────────────
    public interface IOpenAiService
    {
        Task<string> GenerateAnswerAsync(string question, string track, string dayTopic);
        Task<string> GenerateAnswerWithContextAsync(string question, string context);
        Task<string> Generate60DayPlanAsync(string track, string syllabusText, int totalDays);
        Task<List<string>> GenerateQuizQuestionsAsync(string topic, string content);
    }
}

using SGS.Trainix.DTO;

namespace SGS.Trainix.Services.Contract
{
    public interface IQuizService
    {
        Task<List<QuizQuestionDto>> GetQuizForDayAsync(string track, int day);
        Task<QuizResultResponse> SubmitQuizAsync(Guid userId, SubmitQuizRequest request);
    }
}

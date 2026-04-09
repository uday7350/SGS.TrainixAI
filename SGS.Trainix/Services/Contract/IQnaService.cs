using SGS.Trainix.DTO;

namespace SGS.Trainix.Services.Contract
{
    public interface IQnaService
    {
        Task<QnaResponse> AskQuestionAsync(QnaRequest request);
    }
}

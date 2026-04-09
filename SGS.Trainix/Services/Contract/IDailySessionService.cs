using SGS.Trainix.DTO;

namespace SGS.Trainix.Services.Contract
{
    public interface IDailySessionService
    {
        Task<DailySessionResponse> GetTodaySessionAsync(Guid userId);
        Task<List<DayProgressResponse>> GetFullProgressAsync(Guid userId);
    }
}

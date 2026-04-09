using SGS.Trainix.DTO;

namespace SGS.Trainix.Services.Contract
{
    public interface ITrainingPlanService
    {
        Task<List<TrainingPlanResponse>> GetPlanByTrackAsync(string track);
        Task<TrainingPlanResponse?> GetDayPlanAsync(string track, int day);
        Task<TrainingPlanResponse> CreatePlanAsync(TrainingPlanRequest request);
        Task<List<TrainingPlanResponse>> BulkCreatePlanAsync(List<TrainingPlanRequest> plans);
        Task<TrainingPlanResponse> UpdatePlanAsync(Guid id, TrainingPlanRequest request);
        Task DeletePlanAsync(Guid id);
    }
}

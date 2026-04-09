using SGS.Trainix.DTO;

namespace SGS.Trainix.Services.Contract
{
    public interface ISyllabusService
    {
        Task<SyllabusUploadResponse> UploadAndProcessAsync(
            IFormFile file, string track, int totalDays, Guid adminId);
    }
}

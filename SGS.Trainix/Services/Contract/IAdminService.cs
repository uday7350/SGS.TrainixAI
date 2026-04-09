using SGS.Trainix.DTO;

namespace SGS.Trainix.Services.Contract
{
    public interface IAdminService
    {
        Task<AdminDashboardResponse> GetDashboardAsync();
    }
}

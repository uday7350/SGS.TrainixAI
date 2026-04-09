using SGS.Trainix.DTO;

namespace SGS.Trainix.Services.Contract
{
    public interface IAuthService
    {
        Task<AuthResponse> RegisterAsync(RegisterRequest request);
        Task<AuthResponse> LoginAsync(LoginRequest request);
    }
}

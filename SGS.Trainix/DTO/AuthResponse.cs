namespace SGS.Trainix.DTO
{
    public class AuthResponse
    {
        public string Token { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Track { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public int CurrentDay { get; set; }
    }
}

namespace SGS.Trainix.DTO
{
    public class RegisterRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Track { get; set; } = string.Empty; // ".NET" | "PHP" | "Java"
    }
}

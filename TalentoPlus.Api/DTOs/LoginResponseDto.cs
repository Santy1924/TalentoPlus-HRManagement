namespace TalentoPlus.Api.DTOs
{
    public class LoginResponseDto
    {
        public string Token { get; set; } = null!;
        public DateTime ExpiresAt { get; set; }
        public int EmployeeId { get; set; }
        public string FullName { get; set; } = null!;
    }
}

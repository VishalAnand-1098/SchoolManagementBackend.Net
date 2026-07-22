namespace SchoolManagement.Business.DTOs.Auth;

public class LoginRequestDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string CaptchaId { get; set; } = string.Empty;
    public string CaptchaAnswer { get; set; } = string.Empty;
}

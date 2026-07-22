namespace SchoolManagement.Business.DTOs.Auth;

public class CaptchaChallengeDto
{
    public string CaptchaId { get; set; } = string.Empty;
    public string ImageBase64 { get; set; } = string.Empty;
}

public class CaptchaVerifyRequest
{
    public string CaptchaId { get; set; } = string.Empty;
    public string CaptchaAnswer { get; set; } = string.Empty;
}

public class PublicLookupRequestDto
{
    public string EnrollmentNo { get; set; } = string.Empty;
    public Guid SessionId { get; set; }
    public Guid? SchoolId { get; set; }
    public string CaptchaId { get; set; } = string.Empty;
    public string CaptchaAnswer { get; set; } = string.Empty;
}

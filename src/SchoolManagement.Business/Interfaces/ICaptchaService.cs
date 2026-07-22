using SchoolManagement.Business.DTOs.Auth;

namespace SchoolManagement.Business.Interfaces;

public interface ICaptchaService
{
    CaptchaChallengeDto CreateChallenge();
    bool Validate(string captchaId, string answer);
}

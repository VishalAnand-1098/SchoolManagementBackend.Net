using System.Collections.Concurrent;
using System.Text;
using SchoolManagement.Business.DTOs.Auth;
using SchoolManagement.Business.Interfaces;

namespace SchoolManagement.Business.Services;

public class CaptchaService : ICaptchaService
{
    private static readonly ConcurrentDictionary<string, (string Answer, DateTime ExpiresAt)> Store = new();
    private static readonly TimeSpan Ttl = TimeSpan.FromMinutes(5);
    private static readonly Random Rng = new();

    public CaptchaChallengeDto CreateChallenge()
    {
        CleanupExpired();

        var a = Rng.Next(1, 10);
        var b = Rng.Next(1, 10);
        var answer = (a + b).ToString();
        var captchaId = Guid.NewGuid().ToString("N");

        Store[captchaId] = (answer, DateTime.UtcNow.Add(Ttl));

        var svg = $"""
            <svg xmlns="http://www.w3.org/2000/svg" width="160" height="48" viewBox="0 0 160 48">
              <rect width="160" height="48" fill="#f3f4f6"/>
              <line x1="0" y1="12" x2="160" y2="20" stroke="#d1d5db" stroke-width="1"/>
              <line x1="0" y1="30" x2="160" y2="18" stroke="#e5e7eb" stroke-width="1"/>
              <text x="80" y="32" text-anchor="middle" font-family="Segoe UI, Arial, sans-serif"
                    font-size="22" font-weight="700" fill="#1f2937" letter-spacing="2">{a} + {b} = ?</text>
            </svg>
            """;

        var bytes = Encoding.UTF8.GetBytes(svg);
        return new CaptchaChallengeDto
        {
            CaptchaId = captchaId,
            ImageBase64 = Convert.ToBase64String(bytes)
        };
    }

    public bool Validate(string captchaId, string answer)
    {
        if (string.IsNullOrWhiteSpace(captchaId) || string.IsNullOrWhiteSpace(answer))
            return false;

        if (!Store.TryRemove(captchaId.Trim(), out var entry))
            return false;

        if (entry.ExpiresAt < DateTime.UtcNow)
            return false;

        return string.Equals(entry.Answer, answer.Trim(), StringComparison.Ordinal);
    }

    private static void CleanupExpired()
    {
        var now = DateTime.UtcNow;
        foreach (var key in Store.Keys)
        {
            if (Store.TryGetValue(key, out var entry) && entry.ExpiresAt < now)
                Store.TryRemove(key, out _);
        }
    }
}

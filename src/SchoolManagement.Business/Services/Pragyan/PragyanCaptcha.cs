using System.Collections.Concurrent;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using SchoolManagement.Business.DTOs.Pragyan;

namespace SchoolManagement.Business.Services.Pragyan;

/// <summary>
/// Server-side text captcha for the Pragyan public pages (separate from the open-schooling captcha).
/// The answer never leaves the server; each challenge can be checked once and expires after 5 minutes.
/// </summary>
public static class PragyanCaptcha
{
    // Confusing characters (0/O, 1/I/L) are left out.
    private const string Chars = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";
    private static readonly string[] Colors = ["#0b2a5b", "#b5121b", "#1d6b3a", "#6b2d91", "#8a5a00"];
    private static readonly TimeSpan Ttl = TimeSpan.FromMinutes(5);
    private static readonly ConcurrentDictionary<string, (string Answer, DateTime ExpiresAt)> Store = new();

    public static PragyanCaptchaDto Create()
    {
        Cleanup();

        var answer = new string(Enumerable.Range(0, 6).Select(_ => Chars[RandomNumberGenerator.GetInt32(Chars.Length)]).ToArray());
        var id = Guid.NewGuid().ToString("N");
        Store[id] = (answer, DateTime.UtcNow.Add(Ttl));

        var svg = new StringBuilder();
        svg.Append("<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"180\" height=\"50\" viewBox=\"0 0 180 50\">");
        svg.Append("<rect width=\"180\" height=\"50\" fill=\"#eef3fb\"/>");
        for (var i = 0; i < 6; i++)
        {
            svg.Append(Inv($"<line x1=\"{Rnd(0, 180)}\" y1=\"{Rnd(0, 50)}\" x2=\"{Rnd(0, 180)}\" y2=\"{Rnd(0, 50)}\" stroke=\"{Pick()}\" stroke-width=\"1.4\"/>"));
        }
        for (var i = 0; i < answer.Length; i++)
        {
            var x = 14 + i * 27;
            var y = Rnd(30, 36);
            svg.Append(Inv($"<text x=\"{x}\" y=\"{y}\" fill=\"{Pick()}\" font-family=\"Georgia, serif\" font-size=\"26\" font-weight=\"bold\" font-style=\"italic\" transform=\"rotate({Rnd(-25, 25)} {x} {y})\">{answer[i]}</text>"));
        }
        svg.Append("</svg>");

        return new PragyanCaptchaDto
        {
            CaptchaId = id,
            Image = "data:image/svg+xml;base64," + Convert.ToBase64String(Encoding.UTF8.GetBytes(svg.ToString()))
        };
    }

    /// <summary>Checks (and consumes) a challenge. Case-insensitive.</summary>
    public static bool Validate(string? id, string? answer)
    {
        if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(answer)) return false;
        if (!Store.TryRemove(id.Trim(), out var entry)) return false;
        return entry.ExpiresAt >= DateTime.UtcNow &&
               string.Equals(entry.Answer, answer.Trim(), StringComparison.OrdinalIgnoreCase);
    }

    private static int Rnd(int min, int max) => RandomNumberGenerator.GetInt32(min, max + 1);
    private static string Pick() => Colors[RandomNumberGenerator.GetInt32(Colors.Length)];
    private static string Inv(FormattableString s) => s.ToString(CultureInfo.InvariantCulture);

    private static void Cleanup()
    {
        var now = DateTime.UtcNow;
        foreach (var (key, value) in Store)
        {
            if (value.ExpiresAt < now) Store.TryRemove(key, out _);
        }
    }
}

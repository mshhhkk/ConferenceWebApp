using ConferenceWebApp.Application;
using ConferenceWebApp.Application.Interfaces.Repositories;
using ConferenceWebApp.Application.Interfaces.Services;
using ConferenceWebApp.Domain.Entities;
using ConferenceWebApp.Domain.Enums;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SkiaSharp;
using System.Text;

namespace ConferenceWebApp.Infrastructure.Services;

public sealed class InvitationImageService(
    IConfiguration cfg,
    ILogger<InvitationImageService> log,
    IPersonalAccountService pa,
    IReportsRepository reports,
    IUserProfileRepository profiles) : IInvitationImageService
{
    private readonly IConfiguration _cfg = cfg;
    private readonly ILogger<InvitationImageService> _log = log;
    private readonly IPersonalAccountService _pa = pa;
    private readonly IReportsRepository _reports = reports;
    private readonly IUserProfileRepository _profiles = profiles;

    public async Task<Result<InvitationPng>> BuildForUserAsync(
        Guid userId,
        CancellationToken ct = default)
    {
        var profile = await _profiles.GetByUserIdAsync(userId);

        if (profile is null)
            return Result<InvitationPng>.Failure("Профиль не найден");

        var reports = await _reports.GetReportsByUserIdAsync(userId);

        var accepted = reports
            .Where(r => r.Status == ReportStatus.ExtendedThesisApproved)
            .ToList();

        var isPaid =
            profile.Status == ParticipantStatus.ParticipationConfirmed;

        var bytes = RenderPng(profile, accepted, isPaid);

        return Result<InvitationPng>.Success(
            new InvitationPng(bytes));
    }

    private byte[] RenderPng(
        UserProfile profile,
        List<Reports> accepted,
        bool isPaid)
    {
        // A4 @300dpi ≈ 2480x3508
        const int WIDTH = 2480;
        const int HEIGHT = 3508;

        using var bmp = new SKBitmap(
            WIDTH,
            HEIGHT,
            SKColorType.Rgba8888,
            SKAlphaType.Premul);

        using var canvas = new SKCanvas(bmp);

        canvas.Clear(SKColors.White);

        // Typeface
        var tfRegular = SKTypeface.Default;
        var tfBold = SKTypeface.FromFamilyName(
            null,
            SKFontStyle.Bold);

        var tfItalic = SKTypeface.FromFamilyName(
            null,
            SKFontStyle.Italic);

        // Paint
        using var textPaint = new SKPaint
        {
            Color = SKColors.Black,
            IsAntialias = true
        };

        // Fonts
        using var h1Font = new SKFont(tfBold, 60);
        using var h2Font = new SKFont(tfBold, 42);
        using var bodyFont = new SKFont(tfRegular, 36);
        using var bodyItalicFont = new SKFont(tfItalic, 36);
        using var smallFont = new SKFont(tfRegular, 32);

        var cfg = _cfg.GetSection("Invitation");

        string confTitle = cfg["ConferenceTitle"] ?? "";
        string confSubtitle = cfg["ConferenceSubtitle"] ?? "";
        string dates = cfg["DatesLine"] ?? "";
        string venue = cfg["VenueLine"] ?? "";
        string city = cfg["CityCountryLine"] ?? "";
        string feeLine = cfg["FeeLine"] ?? "";
        string bankTitle =
            cfg["BankTitle"] ?? "Банковские реквизиты";

        var bankLines =
            cfg.GetSection("BankLines")
               .Get<string[]>()?
               .ToList()
            ?? [];

        string chairman = cfg["ChairmanFullName"] ?? "";
        string chairPost1 = cfg["ChairmanPostLine1"] ?? "";
        string chairPost2 = cfg["ChairmanPostLine2"] ?? "";

        float margin = 160f;
        float left = margin;
        float right = WIDTH - margin;
        float maxWidth = right - left;
        float y = 220f;

        // Header
        y = DrawWrap(
            canvas,
            confTitle,
            h1Font,
            textPaint,
            left,
            y,
            maxWidth,
            70);

        y = DrawWrap(
            canvas,
            confSubtitle,
            bodyFont,
            textPaint,
            left,
            y + 6,
            maxWidth,
            46);

        y = DrawWrap(
            canvas,
            dates,
            smallFont,
            textPaint,
            left,
            y + 2,
            maxWidth,
            42);

        y = DrawWrap(
            canvas,
            city,
            smallFont,
            textPaint,
            left,
            y + 2,
            maxWidth,
            42);

        // Divider
        using (var pen = new SKPaint
        {
            Color = new SKColor(200, 200, 200),
            StrokeWidth = 1,
            IsAntialias = true
        })
        {
            canvas.DrawLine(
                left,
                y + 24,
                right,
                y + 24,
                pen);
        }

        y += 60;

        // Greeting
        var fullName = BuildSalutation(profile);

        y = DrawWrap(
            canvas,
            fullName,
            h2Font,
            textPaint,
            left,
            y,
            maxWidth,
            56);

        // Intro
        const string intro =
            "По поручению Оргкомитета конференции сообщаем, что Ваш(и) доклад(ы):";

        y = DrawWrap(
            canvas,
            intro,
            bodyFont,
            textPaint,
            left,
            y + 20,
            maxWidth);

        // Accepted reports
        int n = 1;

        foreach (var r in accepted)
        {
            var typeRu =
                r.WorkType == WorkType.Доклад
                    ? "Принят в качестве устного"
                    : "Принят в качестве стендового";

            var section =
                EnumDescriptionGetter.Handle(r.Section);

            var line1 = $"{n}. {r.ReportTheme}";
            var line2 =
                $"{typeRu} в секции: {section}";

            y = DrawWrap(
                canvas,
                line1,
                bodyItalicFont,
                textPaint,
                left,
                y + 18,
                maxWidth);

            y = DrawWrap(
                canvas,
                line2,
                smallFont,
                textPaint,
                left,
                y + 2,
                maxWidth);

            n++;
        }

        // Venue
        y = DrawWrap(
            canvas,
            "Место проведения конференции:",
            h2Font,
            textPaint,
            left,
            y + 26,
            maxWidth,
            50);

        y = DrawWrap(
            canvas,
            venue,
            smallFont,
            textPaint,
            left,
            y + 6,
            maxWidth);

        // Fee
        y = DrawWrap(
            canvas,
            "Организационный взнос:",
            h2Font,
            textPaint,
            left,
            y + 26,
            maxWidth,
            50);

        if (isPaid)
        {
            y = DrawWrap(
                canvas,
                "Оргвзнос получен. Спасибо!",
                smallFont,
                textPaint,
                left,
                y + 6,
                maxWidth);
        }
        else
        {
            y = DrawWrap(
                canvas,
                feeLine,
                smallFont,
                textPaint,
                left,
                y + 6,
                maxWidth);

            y = DrawWrap(
                canvas,
                bankTitle,
                h2Font,
                textPaint,
                left,
                y + 18,
                maxWidth,
                50);

            foreach (var line in bankLines)
            {
                y = DrawWrap(
                    canvas,
                    line,
                    smallFont,
                    textPaint,
                    left,
                    y + 2,
                    maxWidth);
            }
        }

        // Footer
        y = DrawWrap(
            canvas,
            "С уважением,",
            bodyFont,
            textPaint,
            left,
            y + 28,
            maxWidth);

        y = DrawWrap(
            canvas,
            chairPost1,
            smallFont,
            textPaint,
            left,
            y + 6,
            maxWidth);

        y = DrawWrap(
            canvas,
            chairPost2,
            smallFont,
            textPaint,
            left,
            y + 2,
            maxWidth);

        // Signature
        var signPath = ResolveSignaturePath();

        if (signPath is not null)
        {
            using var data = SKData.Create(signPath);
            using var img = SKImage.FromEncodedData(data);

            float signH = 110f;
            float signW =
                img.Width * (signH / img.Height);

            var dst = new SKRect(
                left,
                y + 8,
                left + signW,
                y + 8 + signH);

            canvas.DrawImage(img, dst);

            y += signH + 8;
        }
        else
        {
            _log.LogWarning(
                "signature.png не найден ни в Invitation:SignaturePath, ни в стандартных путях.");
        }

        y = DrawWrap(
            canvas,
            chairman,
            smallFont,
            textPaint,
            left,
            y + 10,
            maxWidth);

        using var image = SKImage.FromBitmap(bmp);

        using var dataEncoded =
            image.Encode(
                SKEncodedImageFormat.Png,
                100);

        return dataEncoded.ToArray();
    }

    private string? ResolveSignaturePath()
    {
        var raw = _cfg["Invitation:SignaturePath"];

        if (!string.IsNullOrWhiteSpace(raw))
        {
            var configured =
                Path.IsPathRooted(raw)
                    ? raw
                    : Path.Combine(
                        Directory.GetCurrentDirectory(),
                        raw);

            if (File.Exists(configured))
                return configured;

            _log.LogWarning(
                "Invitation:SignaturePath задан, но файл не найден: {Path}",
                configured);
        }

        var candidates = new[]
        {
            Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                "images",
                "signature.png"),

            Path.Combine(
                Directory.GetCurrentDirectory(),
                "assets",
                "signature.png"),

            Path.Combine(
                AppContext.BaseDirectory,
                "signature.png"),
        };

        foreach (var path in candidates)
        {
            if (File.Exists(path))
                return path;
        }

        return null;
    }

    private static string BuildSalutation(UserProfile p)
    {
        string fio =
            !string.IsNullOrWhiteSpace(p.FirstName) &&
            !string.IsNullOrWhiteSpace(p.MiddleName)
                ? $"{p.FirstName} {p.MiddleName} {p.LastName}".Trim()
                : $"{p.FirstName} {p.LastName}".Trim();

        return $"Уважаемый(ая) {fio}!";
    }

    private static float DrawWrap(
        SKCanvas canvas,
        string text,
        SKFont font,
        SKPaint paint,
        float x,
        float y,
        float maxWidth,
        float lineStep = 44)
    {
        foreach (var line in Wrap(
                     text ?? string.Empty,
                     font,
                     maxWidth))
        {
            canvas.DrawText(
                line,
                x,
                y,
                font,
                paint);

            y += lineStep;
        }

        return y;
    }

    private static IEnumerable<string> Wrap(
        string text,
        SKFont font,
        float maxWidth)
    {
        var words = (text ?? string.Empty)
            .Split(
                ' ',
                StringSplitOptions.RemoveEmptyEntries);

        var sb = new StringBuilder();

        foreach (var word in words)
        {
            var probe =
                sb.Length == 0
                    ? word
                    : $"{sb} {word}";

            if (font.MeasureText(probe) <= maxWidth)
            {
                if (sb.Length > 0)
                    sb.Append(' ');

                sb.Append(word);
            }
            else
            {
                if (sb.Length > 0)
                {
                    yield return sb.ToString();
                    sb.Clear();
                }

                if (font.MeasureText(word) > maxWidth)
                {
                    yield return word;
                }
                else
                {
                    sb.Append(word);
                }
            }
        }

        if (sb.Length > 0)
            yield return sb.ToString();
    }
}

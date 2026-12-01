using ConferenceWebApp.Application.DTOs.AuthDTOs;
using ConferenceWebApp.Application.Interfaces.Services;
using ConferenceWebApp.Domain;
using ConferenceWebApp.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace ConferenceWebApp.Application.Services;

public class AuthService(
    UserManager<User> userManager,
    SignInManager<User> signInManager,
    IUserProfileService userProfileService,
    IHttpContextAccessor httpContextAccessor,
    ITwoFactorService twoFactorService,
    IEmailSender emailSender,
    ILogger<AuthService> logger,
    IConfiguration cfg) : IAuthService
{
    private readonly UserManager<User> _userManager = userManager;
    private readonly SignInManager<User> _signInManager = signInManager;
    private readonly IEmailSender _emailSender = emailSender;
    private readonly ITwoFactorService _twoFactorService = twoFactorService;
    private readonly IUserProfileService _userProfileService = userProfileService;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly ILogger<AuthService> _logger = logger;
    private readonly IConfiguration _cfg = cfg;

    public async Task<Result> RegisterAsync(RegisterDTO dto)
    {
        _logger.RegistrationStarted(dto.Email);

        var existingUser = await _userManager.FindByEmailAsync(dto.Email);
        if (existingUser != null)
        {
            _logger.RegistrationDuplicate(dto.Email);
            return Result.Failure("User exists");
        }

        var user = new User(Guid.NewGuid(), dto.Email);
        var result = await _userManager.CreateAsync(user, dto.Password);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            _logger.RegistrationFailed(dto.Email, errors);
            return Result.Failure(errors);
        }

        await _userManager.AddToRoleAsync(user, "Participant");

        _logger.RegistrationSuccess(dto.Email);
        return Result.Success();
    }

    public async Task<Result<string>> ConfirmEmailAsync(Guid userId, string token)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
        {
            _logger.UserProfileNotFound(userId.ToString());
            return Result<string>.Failure("User not found");
        }

        var result = await _userManager.ConfirmEmailAsync(user, token);
        if (!result.Succeeded)
        {
            _logger.EmailConfirmFailed(user.Email, userId.ToString());
            return Result<string>.Failure("Email confirm failed");
        }

        _logger.EmailConfirmed(user.Email);
        return Result<string>.Success(user.Email);
    }

    public async Task<Result> SendTwoStepCodeAsync(LoginDTO dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null || !await _userManager.CheckPasswordAsync(user, dto.Password))
        {
            _logger.LoginFailed(dto.Email);
            return Result.Failure("Invalid credentials");
        }

        var code = _twoFactorService.GenerateCode();
        await _twoFactorService.StoreCodeAsync(dto.Email, code);
        await _emailSender.SendAsync(dto.Email, "2FA", code);

        _logger.TwoFaSent(dto.Email);
        return Result.Success();
    }

    public async Task<Result<User>> VerifyTwoStepsAuthAsync(Verify2SADTO dto)
    {
        if (!await _twoFactorService.ValidateCodeAsync(dto.Email, dto.Code))
        {
            _logger.TwoFaInvalid(dto.Email);
            return Result<User>.Failure("Invalid code");
        }

        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null)
            return Result<User>.Failure("User not found");

        await _signInManager.SignInAsync(user, true);

        _logger.TwoFaSuccess(dto.Email);
        return Result<User>.Success(user);
    }

    public async Task<Result> ResendConfirmationEmailAsync(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return Result.Failure("E-mail не задан");

        _logger.ResendConfirmationStarted(email);

        var user = await _userManager.FindByEmailAsync(email);
        if (user is null)
        {
            _logger.ResendConfirmationUserNotFound(email);
            return Result.Failure("Пользователь не найден");
        }

        if (user.EmailConfirmed)
        {
            _logger.ResendConfirmationAlreadyConfirmed(email);
            return Result.Success();
        }

        var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);

        var baseUrl = Environment.GetEnvironmentVariable("APP_BASE_URL")
              ?? _cfg["App:BaseUrl"]
              ?? throw new InvalidOperationException("APP_BASE_URL не настроен");

        var url = $"{baseUrl}/Auth/ConfirmEmail?userId={user.Id}&token={Uri.EscapeDataString(token)}";

        var subject = "Подтверждение e-mail";
        var body = $@"
        <p>Здравствуйте!</p>
        <p>Подтвердите адрес электронной почты, перейдя по ссылке:</p>
        <p><a href=""{url}"">Подтвердить e-mail</a></p>
        <p>Если вы не регистрировались, просто игнорируйте это письмо.</p>";

        await _emailSender.SendAsync(user.Email!, subject, body);

        _logger.ResendConfirmationSent(email);

        return Result.Success();
    }

    public async Task<Result> LogoutAsync()
    {
        var email = _httpContextAccessor.HttpContext?.User.Identity?.Name ?? "Anonymous";

        await _signInManager.SignOutAsync();
        _httpContextAccessor.HttpContext?.Session.Clear();

        _logger.Logout(email);
        return Result.Success();
    }
}
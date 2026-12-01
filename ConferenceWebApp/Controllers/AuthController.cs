using ConferenceWebApp.Application.DTOs.AuthDTOs;
using ConferenceWebApp.Application.Interfaces.ServiceOrchestrators;
using ConferenceWebApp.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConferenceWebApp.Controllers;

[Authorize]
public class AuthController(
    IAuthService authService,
    IUserProfileService userProfileService,
    ISessionService sessionService,
    IAuthenticationOrchestrator authOrchestrator,
    ILogger<AuthController> logger) : BaseController(userProfileService, logger)
{
    private readonly IAuthService _authService = authService;
    private readonly ISessionService _sessionService = sessionService;
    private readonly IAuthenticationOrchestrator _authOrchestrator = authOrchestrator;

    [AllowAnonymous]
    public IActionResult Login() => View();

    [AllowAnonymous]
    public IActionResult Register() => View();

    [AllowAnonymous]
    public IActionResult Verify2SA() => View();

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginDTO dto, [FromServices] FluentValidation.IValidator<LoginDTO> validator, CancellationToken ct)
    {
        var vr = await validator.ValidateAsync(dto, ct);
        if (!vr.IsValid)
        {
            foreach (var e in vr.Errors)
                ModelState.AddModelError(e.PropertyName, e.ErrorMessage);
        }

        if (!ValidateModelState(dto)) return View(dto);

        var result = await _authService.SendTwoStepCodeAsync(dto);
        if (!result.IsSuccess)
        {
            TempData["Error"] = result.ErrorMessage;
            return View(dto);
        }

        TempData["2fa_email"] = dto.Email;
        return RedirectToAction("Verify2SA", new { email = dto.Email });
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterDTO dto, [FromServices] FluentValidation.IValidator<RegisterDTO> validator, CancellationToken ct)
    {
        var vr = await validator.ValidateAsync(dto, ct);
        if (!vr.IsValid)
        {
            foreach (var e in vr.Errors)
                ModelState.AddModelError(e.PropertyName, e.ErrorMessage);
        }

        if (!ValidateModelState(dto)) return View(dto);

        var result = await _authService.RegisterAsync(dto);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            return View(dto);
        }

        return View("CheckYourEmail");
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Verify2SA(Verify2SADTO dto, CancellationToken ct)
    {
        var result = await _authOrchestrator.CompleteTwoFactorLoginAsync(dto, ct);
        if (!result.IsSuccess)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction("Index");
        }

        _sessionService.SaveSession("UserProfile", result.Value.UserProfile);
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Logout(CancellationToken ct)
    {
        await _authService.LogoutAsync();
        _sessionService.DeleteSession("UserProfile");
        return RedirectToAction("Index", "Home");
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> ConfirmEmail(string userId, string token, CancellationToken ct)
    {
        if (!Guid.TryParse(userId, out var guidUserId))
            return BadRequest("Некорректная ссылка");

        var result = await _authOrchestrator.ConfirmEmailAndOnboardAsync(guidUserId, token, ct);
        if (!result.IsSuccess)
            return BadRequest(result.ErrorMessage);

        if (result.Value.ReportsAdded > 0)
            TempData["Success"] = $"Подтянули доклады: {result.Value.ReportsAdded}. Пожалуйста, заполните личный профиль.";

        _sessionService.SaveSession("UserProfile", result.Value.UserProfile);
        return RedirectToAction("Edit", "PersonalAccount");
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResendConfirmation([FromForm] string email, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            TempData["Error"] = "Укажите e-mail.";
            return RedirectToAction("Register");
        }

        var res = await _authService.ResendConfirmationEmailAsync(email);
        if (!res.IsSuccess)
        {
            TempData["Error"] = res.ErrorMessage ?? "Не удалось отправить письмо.";
            return RedirectToAction("Register");
        }

        TempData["Success"] = "Письмо с подтверждением отправлено.";
        return RedirectToAction("CheckYourEmail");
    }
}
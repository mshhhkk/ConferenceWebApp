using ConferenceWebApp.Application.DTOs.AuthDTOs;
using ConferenceWebApp.Application.Interfaces.Services;
using ConferenceWebApp.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ConferenceWebApp.Controllers;

[Authorize]
public class AuthController(
    IAuthService authService,
    IUserProfileService userProfileService,
    ISessionService sessionService,
    IReportLinkingService linkingService,
    ILogger<AuthController> logger) : BaseController(userProfileService, logger)
{
    private readonly IAuthService _authService = authService;
    private readonly ISessionService _sessionService = sessionService;
    private readonly IUserProfileService _userProfileService = userProfileService;
    private readonly IReportLinkingService _linkingService = linkingService;
    private readonly ILogger<AuthController> _logger = logger;

    [AllowAnonymous]
    public IActionResult Login() => View();

    [AllowAnonymous]
    public IActionResult Register() => View();

    [AllowAnonymous]
    public IActionResult Verify2SA() => View();

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(
        LoginDTO dto,
        [FromServices] FluentValidation.IValidator<LoginDTO> validator)
    {
        var vr = await validator.ValidateAsync(dto);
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
    public async Task<IActionResult> Register(
        RegisterDTO dto,
        [FromServices] FluentValidation.IValidator<RegisterDTO> validator)
    {
        var vr = await validator.ValidateAsync(dto);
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
    public async Task<IActionResult> Verify2SA(Verify2SADTO dto)
    {
        var result = await _authService.VerifyTwoStepsAuthAsync(dto);
        if (!result.IsSuccess)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction("Index");
        }

        if (RequireUserId(out var userId) is { } redirect) return redirect;

        var userProfileResult = await _userProfileService.GetByUserIdAsync(userId);
        if (!userProfileResult.IsSuccess)
        {
            TempData["Error"] = userProfileResult.ErrorMessage;
            return View();
        }

        _sessionService.SaveSession("UserProfile", userProfileResult.Value);
        return RedirectToAction("Index", "Home");
    }


    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        var email = User.Identity?.Name ?? "Anonymous";
        await _authService.LogoutAsync();
        _sessionService.DeleteSession("UserProfile");

        _logger.LogInformation("Пользователь {Email} вышел из системы", email);
        return RedirectToAction("Index", "Home");
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> ConfirmEmail(string userId, string token)
    {
        if (RequireUserId(out var guidUserId) is { } redirect) return redirect; // TO DO CORRECT PROCESSING WITH USER CREATION ERROR

        var result = await _authService.ConfirmEmailAsync(guidUserId, token);
        if (!result.IsSuccess)
            return BadRequest(result.ErrorMessage);

        var bindingResult = await _linkingService.BindReportByUserIdAsync(guidUserId);
        if (bindingResult.Added > 0)
            TempData["Success"] = $"Подтянули доклады: {bindingResult.Added}. Пожалуйста, заполните личный профиль."; // TO DO ADD PROCCESING OF FAILRE
       
        var userProfileResult = await _userProfileService.GetByUserIdAsync(guidUserId);
        if (!userProfileResult.IsSuccess)
        {
            TempData["Error"] = userProfileResult.ErrorMessage;
            return RedirectToAction("Login", "Auth");
        }

        _sessionService.SaveSession("UserProfile", userProfileResult.Value);
        return RedirectToAction("Edit", "PersonalAccount");
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResendConfirmation([FromForm] string email)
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
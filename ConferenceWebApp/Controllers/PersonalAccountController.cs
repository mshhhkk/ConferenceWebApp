using ConferenceWebApp.Application.DTOs.PersonalAccountDTOs;
using ConferenceWebApp.Application.Interfaces.Services;
using ConferenceWebApp.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ConferenceWebApp.Controllers;

[Authorize]
public class PersonalAccountController(
    UserManager<User> userManager,
    IUserProfileService userProfileService,
    IPersonalAccountService personalAccountService,
    IReportLinkingService linkingService,
    ISessionService sessionService,
    IInvitationImageService invitationImageService,
    IAuthService authService,
    ILogger<PersonalAccountController> logger) : BaseController(userProfileService, logger)
{
    private readonly UserManager<User> _userManager = userManager;
    private readonly IPersonalAccountService _personalAccountService = personalAccountService;
    private readonly ISessionService _sessionService = sessionService;
    private readonly IAuthService _authService = authService;
    private readonly IInvitationImageService _invitationImageService = invitationImageService;
    private readonly IReportLinkingService _linkingService = linkingService;
    private readonly IUserProfileService _userProfileService = userProfileService;

    public async Task<IActionResult> Edit()
    {
        if (RequireUserId(out var userId) is { } redirect) return redirect;

        var result = await _personalAccountService.GetProfileToEditByUserIdAsync(userId);
        if (!result.IsSuccess)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction("Login", "Auth");
        }

        return View(result.Value);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditUserDTO dto)
    {
        if (!ModelState.IsValid)
        {
            if (dto.Photo == null && !dto.RemovePhoto)
            {
                dto.PhotoUrl = "~/images/user.svg";
            }
            return View(dto);
        }

        if (RequireUserId(out var userId) is { } redirect) return redirect;

        var result = await _personalAccountService.UpdateProfileAsync(userId, dto);
        if (!result.IsSuccess)
        {
            TempData["Error"] = result.ErrorMessage;
            return View(dto);
        }

        var userProfile = await _userProfileService.GetByUserIdAsync(userId);
        if (userProfile.IsSuccess)
        {
            _sessionService.UpdateSession("UserProfile", userProfile.Value);
        }

        try
        {
            var bind = await _linkingService.BindByNameAsync(userId, dto.LastName, dto.FirstName, dto.MiddleName);

            if (bind.Added > 0)
                TempData["Success"] = $"Подтянули доклады: {bind.Added}.";
        }
        catch (Exception)
        {
            TempData["Error"] = "Доклады не найдены, пожалуйста, обратитесь к администратору";
        }

        return RedirectToAction("Index", "Reports");
    }

    [HttpGet]
    public async Task<IActionResult> DownloadInvitationPng(CancellationToken ct)
    {
        if (RequireUserId(out var userId) is { } redirect) return redirect;

        try
        {
            var result = await _invitationImageService.BuildForUserAsync(userId, ct);

            if (!result.IsSuccess || result.Value is null)
            {
                var err = result.ErrorMessage ?? "Не удалось сформировать приглашение.";
                TempData["Error"] = err;
                return RedirectToAction("Edit");
            }

            var bytes = result.Value.Bytes;

            Response.GetTypedHeaders().CacheControl =
                new Microsoft.Net.Http.Headers.CacheControlHeaderValue
                {
                    NoStore = true,
                    NoCache = true
                };

            return File(bytes, "image/png", "Invitation.png");
        }
        catch (Exception)
        {
            TempData["Error"] = "Произошла ошибка при формировании приглашения.";
            return RedirectToAction("Edit");
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAccount()
    {
        if (RequireUserId(out var userId) is { } redirect) return redirect;

        if (userId == Guid.Empty)
            return RedirectToAction("Index");

        try
        {
            var result = await _personalAccountService.DeleteAccountAsync(userId);
            if (!result.IsSuccess)
            {
                TempData["Error"] = result.ErrorMessage ?? "Не удалось удалить аккаунт.";
                return RedirectToAction(nameof(Edit));
            }

            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
            {
                return RedirectToAction("Edit", "PersonalAccount");
            }

            var delResult = await _userManager.DeleteAsync(user);
            if (!delResult.Succeeded)
            {
                return RedirectToAction("Edit", "PersonalAccount");
            }

            await _authService.LogoutAsync();
            _sessionService.DeleteSession("UserProfile");

            TempData["Success"] = "Аккаунт успешно удалён.";
            return RedirectToAction("Index", "Home");
        }
        catch (Exception)
        {
            TempData["Error"] = "Произошла ошибка при удалении аккаунта. Попробуйте позже.";
            return RedirectToAction(nameof(Edit));
        }
    }
}
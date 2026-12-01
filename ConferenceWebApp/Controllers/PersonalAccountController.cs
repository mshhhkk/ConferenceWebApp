using ConferenceWebApp.Application.DTOs.PersonalAccountDTOs;
using ConferenceWebApp.Application.Interfaces.ServiceOrchestrators;
using ConferenceWebApp.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConferenceWebApp.Controllers;

[Authorize]
public class PersonalAccountController(
    IUserProfileService userProfileService,
    IPersonalAccountService personalAccountService,
    ISessionService sessionService,
    IInvitationImageService invitationImageService,
    IPersonalAccountOrchestrator orchestrator,
    ILogger<PersonalAccountController> logger) : BaseController(userProfileService, logger)
{
    private readonly IPersonalAccountService _personalAccountService = personalAccountService;
    private readonly ISessionService _sessionService = sessionService;
    private readonly IInvitationImageService _invitationImageService = invitationImageService;
    private readonly IPersonalAccountOrchestrator _orchestrator = orchestrator;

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
    public async Task<IActionResult> Edit(EditUserDTO dto, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            if (dto.Photo == null && !dto.RemovePhoto)
                dto.PhotoUrl = "~/images/user.svg";
            return View(dto);
        }

        if (RequireUserId(out var userId) is { } redirect) return redirect;

        var result = await _orchestrator.UpdateProfileAndBindReportsAsync(userId, dto, ct);
        if (!result.IsSuccess)
        {
            TempData["Error"] = result.ErrorMessage;
            return View(dto);
        }

        _sessionService.UpdateSession("UserProfile", result.Value.UserProfile);

        if (result.Value.ReportsAdded > 0)
            TempData["Success"] = $"Подтянули доклады: {result.Value.ReportsAdded}.";

        return RedirectToAction("Index", "Reports");
    }

    [HttpGet]
    public async Task<IActionResult> DownloadInvitationPng(CancellationToken ct)
    {
        if (RequireUserId(out var userId) is { } redirect) return redirect;

        var result = await _invitationImageService.BuildForUserAsync(userId, ct);
        if (!result.IsSuccess || result.Value is null)
        {
            TempData["Error"] = result.ErrorMessage ?? "Не удалось сформировать приглашение.";
            return RedirectToAction("Edit");
        }

        Response.GetTypedHeaders().CacheControl = new Microsoft.Net.Http.Headers.CacheControlHeaderValue
        {
            NoStore = true,
            NoCache = true
        };

        return File(result.Value.Bytes, "image/png", "Invitation.png");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAccount(CancellationToken ct)
    {
        if (RequireUserId(out var userId) is { } redirect) return redirect;

        var result = await _orchestrator.DeleteAccountAndLogoutAsync(userId, ct);
        if (!result.IsSuccess)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction(nameof(Edit));
        }

        _sessionService.DeleteSession("UserProfile");
        TempData["Success"] = "Аккаунт успешно удалён.";
        return RedirectToAction("Index", "Home");
    }
}
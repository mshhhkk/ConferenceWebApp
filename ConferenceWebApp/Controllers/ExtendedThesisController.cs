using ConferenceWebApp.Application.Controllers;
using ConferenceWebApp.Application.DTOs.PersonalAccountDTOs;
using ConferenceWebApp.Application.Interfaces.Services;
using ConferenceWebApp.Controllers;
using ConferenceWebApp.Domain.Entities;
using ConferenceWebApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

[Authorize]
public class ExtendedThesisController(
    IExtendedThesisService thesisService,
    IUserProfileService userProfileService,
    ILogger<ExtendedThesisController> logger) : BaseController(userProfileService, logger)
{
    private readonly IExtendedThesisService _thesisService = thesisService;

    public async Task<IActionResult> Index()
    {
        if (RequireUserId(out var userId) is { } redirect) return redirect;

        var userProfile = GetUserProfileFromSession();
        if (userProfile is null) return RedirectToAction("Login", "Auth");

        var resultExtThesis = await _thesisService.GetExtendedThesisesAsync(userId);
        if (!resultExtThesis.IsSuccess)
        {
            ViewBag.ErrorMessage = resultExtThesis.ErrorMessage;
            return View(new ExtendedThesisViewModel
            {
                UserProfile = userProfile,
                ReportsWithoutTheses = resultExtThesis.Value.ReportsWithoutTheses
            });
        }

        var vm = new ExtendedThesisViewModel
        {
            UserProfile = userProfile,
            ReportsWithTheses = resultExtThesis.Value.ReportsWithTheses,
            ReportsWithoutTheses = resultExtThesis.Value.ReportsWithoutTheses
        };
        return View(vm);
    }

    public async Task<IActionResult> Edit(Guid reportId)
    {
        if (RequireUserId(out var userId) is { } redirect) return redirect;

        var userProfile = GetUserProfileFromSession();
        if (userProfile is null) return RedirectToAction("Login", "Auth");

        var result = await _thesisService.GetThesisAsync(userId, reportId);
        if (!result.IsSuccess)
        {
            ViewBag.ErrorMessage = result.ErrorMessage;
            return View("Error");
        }

        var vm = new EditExtendedThesisViewModel
        {
            UserProfile = userProfile,
            Thesis = result.Value
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditExtendedThesisViewModel vm)
    {
        if (RequireUserId(out var userId) is { } redirect) return redirect;

        var result = await _thesisService.TryUpdateExtendedThesisAsync(userId, vm.Thesis);
        if (!result.IsSuccess)
        {
            TempData["Error"] = result.ErrorMessage;
            return View(vm);
        }
        TempData["Success"] = "Расширенный тезис успешно обновлен!";
        return RedirectToAction(nameof(Index));
    }
}

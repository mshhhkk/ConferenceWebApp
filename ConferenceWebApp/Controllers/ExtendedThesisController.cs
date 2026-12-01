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
    private readonly IUserProfileService _userProfileService = userProfileService;
    private readonly ILogger<ExtendedThesisController> _logger = logger;

    public async Task<IActionResult> Index()
    {
        if (RequireUserId(out var userId) is { } redirect) return redirect;

        var userProfileJson = HttpContext.Session.GetString("UserProfile");
        if (string.IsNullOrEmpty(userProfileJson))
        {
            return RedirectToAction("Login", "Auth");
        }

        var userProfile = JsonConvert.DeserializeObject<UserProfileDTO>(userProfileJson);
        if (userProfile == null)
        { 
            TempData["Error"] = "Не удалось загрузить профиль пользователя.";
            return RedirectToAction("Login", "Auth");
        }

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

        var userProfileJson = HttpContext.Session.GetString("UserProfile");
        if (string.IsNullOrEmpty(userProfileJson))
        {
            return RedirectToAction("Login", "Auth");
        }

        var userProfile = JsonConvert.DeserializeObject<UserProfileDTO>(userProfileJson);
        if (userProfile == null)
        {
            TempData["Error"] = "Не удалось загрузить профиль пользователя.";
            return RedirectToAction("Login", "Auth");
        }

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

        var resultEdit = await _thesisService.GetThesisAsync(userId, vm.Thesis.ReportId);
        if (!resultEdit.IsSuccess)
        {
            TempData["Error"] = resultEdit.ErrorMessage;
            return View(vm);
        }

        var result = await _thesisService.UpdateExtendedThesisAsync(userId, vm.Thesis);
        if (!result.IsSuccess)
        {
            TempData["Error"] = result.ErrorMessage;
            return View(vm);
        }
        TempData["Success"] = "Расширенный тезис успешно обновлен!";
        return RedirectToAction(nameof(Index));
    }
}

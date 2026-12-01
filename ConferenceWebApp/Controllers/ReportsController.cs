using ConferenceWebApp.Application.DTOs.PersonalAccountDTOs;
using ConferenceWebApp.Application.DTOs.ReportsDTOs;
using ConferenceWebApp.Application.Interfaces.Services;
using ConferenceWebApp.Application.Validation;
using ConferenceWebApp.Domain.Entities;
using ConferenceWebApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace ConferenceWebApp.Controllers;

[Authorize]
public class ReportsController(
    IReportService reportService,
    IUserProfileService userProfileService,
    ILogger<ReportsController> logger) : BaseController(userProfileService, logger)
{
    private readonly IReportService _reportService = reportService;

    public async Task<IActionResult> Index()
    {
        if (RequireUserId(out var userId) is { } redirect) return redirect;

        var userProfileJson = HttpContext.Session.GetString("UserProfile");
        if (string.IsNullOrEmpty(userProfileJson))
            return RedirectToAction("Login", "Auth");

        var userProfile = JsonConvert.DeserializeObject<UserProfileDTO>(userProfileJson);
        if (userProfile == null)
        {
            TempData["Error"] = "Не удалось загрузить профиль пользователя.";
            return RedirectToAction("Login", "Auth");
        }

        var reportsResult = await _reportService.GetReportsByUserIdAsync(userId);
        if (!reportsResult.IsSuccess)
        {
            return View(new UserReportsViewModel
            {
                UserProfile = userProfile,
                Reports = new List<ReportDTO>()
            });
        }

        var vm = new UserReportsViewModel
        {
            UserProfile = userProfile,
            Reports = reportsResult.Value
        };

        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> Add()
    {
        if (RequireUserId(out var userId) is { } redirect) return redirect;

        var userProfileJson = HttpContext.Session.GetString("UserProfile");
        if (string.IsNullOrEmpty(userProfileJson))
            return RedirectToAction("Login", "Auth");

        var userProfile = JsonConvert.DeserializeObject<UserProfileDTO>(userProfileJson);

        return View(new AddReportViewModel { UserProfile = userProfile!, Report = new AddReportDTO() });
    }

    [ValidateAntiForgeryToken]
    [HttpPost]
    public async Task<IActionResult> Add(AddReportViewModel vm)
    {
        if (RequireUserId(out var userId) is { } redirect) return redirect;

        var userProfileJson = HttpContext.Session.GetString("UserProfile");
        if (string.IsNullOrEmpty(userProfileJson))
            return RedirectToAction("Login", "Auth");

        var userProfile = JsonConvert.DeserializeObject<UserProfileDTO>(userProfileJson);

        var validator = new AddReportValidator();
        var validationResult = validator.Validate(vm.Report);
        if (!validationResult.IsValid)
        {
            foreach (var failure in validationResult.Errors)
            {
                ModelState.AddModelError($"Report.{failure.PropertyName}", failure.ErrorMessage);
            }
            vm.UserProfile = userProfile!;
            return View(vm);
        }

        var result = await _reportService.AddReportAsync(vm.Report!, userId);
        if (!result.IsSuccess)
        {
            TempData["Error"] = result.ErrorMessage;
            vm.UserProfile = userProfile!;
            return View(vm);
        }

        TempData["Success"] = "Доклад успешно добавлен!";
        return RedirectToAction("Index");
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id)
    {
        if (RequireUserId(out var userId) is { } redirect) return redirect;

        var userProfileJson = HttpContext.Session.GetString("UserProfile");
        if (string.IsNullOrEmpty(userProfileJson))
            return RedirectToAction("Login", "Auth");

        var userProfile = JsonConvert.DeserializeObject<UserProfileDTO>(userProfileJson);

        var result = await _reportService.GetReportForEditAsync(id, userId);
        if (!result.IsSuccess)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction("Index");
        }

        var vm = new EditReportViewModel
        {
            UserProfile = userProfile!,
            Report = result.Value
        };

        return View(vm);
    }

    [ValidateAntiForgeryToken]
    [HttpPost]
    public async Task<IActionResult> Edit(EditReportViewModel vm)
    {
        if (RequireUserId(out var userId) is { } redirect) return redirect;

        var userProfileJson = HttpContext.Session.GetString("UserProfile");
        if (string.IsNullOrEmpty(userProfileJson))
            return RedirectToAction("Login", "Auth");

        var validator = new EditReportValidator();
        var validationResult = validator.Validate(vm.Report);

        if (!validationResult.IsValid)
        {
            var userProfile = JsonConvert.DeserializeObject<UserProfileDTO>(userProfileJson);
            vm.UserProfile = userProfile!;
            return View(vm);
        }

        var result = await _reportService.UpdateReportAsync(vm.Report!, userId);
        if (!result.IsSuccess)
        {
            TempData["Error"] = result.ErrorMessage;
            var userProfile = JsonConvert.DeserializeObject<UserProfileDTO>(userProfileJson);
            vm.UserProfile = userProfile!;
            return View(vm);
        }

        TempData["Success"] = "Доклад обновлён!";
        return RedirectToAction("Index");
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        if (RequireUserId(out var userId) is { } redirect) return redirect;

        var result = await _reportService.DeleteReportAsync(id, userId);
        if (!result.IsSuccess)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction("Index");
        }

        TempData["Success"] = "Доклад успешно удален!";
        return RedirectToAction("Index");
    }

    [HttpGet]
    public async Task<IActionResult> Download(Guid id)
    {
        if (RequireUserId(out var userId) is { } redirect) return redirect;

        var result = await _reportService.DownloadReportAsync(id, userId);
        if (!result.IsSuccess)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction("Index");
        }

        return result.Value;
    }
}
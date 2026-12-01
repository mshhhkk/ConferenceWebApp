using ConferenceWebApp.Application.Controllers;
using ConferenceWebApp.Application.DTOs.ReportsRefferDTOs;
using ConferenceWebApp.Application.Interfaces.Services;
using ConferenceWebApp.Controllers;
using ConferenceWebApp.Domain.Entities;
using ConferenceWebApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ConferenceWebApp.Controllers;

[Authorize]
public class ReportsRefferalController : BaseController
{
    private readonly UserManager<User> _userManager;
    private readonly IReportsReferralService _reportsReferralService;
    private readonly IUserProfileService _userProfileService;

    public ReportsRefferalController(
        UserManager<User> userManager,
        IReportsReferralService reportsReferralService,
        IUserProfileService userProfileService,
        ILogger<ReportsRefferalController> logger) : base(userProfileService, logger)
    {
        _userManager = userManager;
        _reportsReferralService = reportsReferralService;
        _userProfileService = userProfileService;
    }

    public async Task<IActionResult> Index()
    {
        if (RequireUserId(out var userId) is { } redirect) return redirect;

        var resultUserProfile = await _userProfileService.GetByUserIdAsync(userId);
        if (!resultUserProfile.IsSuccess)
        {
            ViewBag.Message = resultUserProfile.ErrorMessage;
            return View("Error");
        }

        var resultReports = await _reportsReferralService.GetApprovedReportsForReferral(userId);
        if (!resultReports.IsSuccess)
        {
            var emptyVm = new ApprovedReportsForReferralViewModel
            {
                UserProfile = resultUserProfile.Value,
                IncomingTransfers = new List<ApprovedReportToRefferalDTO>(),
                Reports = new List<ApprovedReportToRefferalDTO>(),
            };
            TempData["Error"] = resultReports.ErrorMessage;
            return View(emptyVm);
        }

        var vm = new ApprovedReportsForReferralViewModel
        {
            UserProfile = resultUserProfile.Value,
            IncomingTransfers = resultReports.Value.IncomingTransfers!,
            Reports = resultReports.Value.Reports!
        };

        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> RefferSearch(Guid reportId, string? query)
    {
        var q = query ?? string.Empty;
        var model = await _reportsReferralService.SearchUsersForReferral(reportId, q);
        return Json(new { users = model.Users });
    }

    [HttpPost]
    public async Task<IActionResult> Reffer(Guid reportId, Guid targetUserId)
    {
        if (RequireUserId(out var userId) is { } redirect) return redirect;

        var refferResult = await _reportsReferralService.ReferReport(reportId, targetUserId, userId);
        if (!refferResult.IsSuccess)
        {
            TempData["Error"] = refferResult.ErrorMessage;
            return RedirectToAction("Index");
        }

        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> ConfirmTransfer(Guid reportId, Guid targetUserId)
    {
        if (RequireUserId(out var userId) is { } redirect) return redirect;

        var confirmResult = await _reportsReferralService.ConfirmTransfer(reportId, targetUserId);
        if (!confirmResult.IsSuccess)
        {
            TempData["Error"] = confirmResult.ErrorMessage;
            return RedirectToAction("Index");
        }

        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> CancelTransfer(Guid reportId)
    {
        if (RequireUserId(out var userId) is { } redirect) return redirect;

        var cancelResult = await _reportsReferralService.CancelTransfer(reportId, userId);
        if (!cancelResult.IsSuccess)
        {
            TempData["Error"] = cancelResult.ErrorMessage;
            return RedirectToAction("Index");
        }

        return RedirectToAction("Index");
    }
}
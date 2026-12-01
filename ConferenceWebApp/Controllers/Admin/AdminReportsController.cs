using ConferenceWebApp.Application.Interfaces.Services;
using ConferenceWebApp.Application.Interfaces.Services.Admin;
using ConferenceWebApp.Controllers;
using ConferenceWebApp.Domain.Constants;
using ConferenceWebApp.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ConferenceWebApp.Controllers.Admin;

[Authorize(Roles = SystemRoles.Admin)]
public class AdminReportsController(
    IReportAdminService reportService,
    IUserProfileService userProfileService,
    IWebHostEnvironment env,
    ILogger<AdminReportsController> logger) : BaseController(userProfileService, logger)
{
    private readonly IReportAdminService _reportService = reportService;
    private readonly IWebHostEnvironment _env = env;

    public async Task<IActionResult> Index(string? search)
    {
        var model = await _reportService.GetFilteredReportsAsync(search);
        return View(model);
    }

    public async Task<IActionResult> Download(Guid id)
    {
        var relativePath = await _reportService.GetReportFilePathAsync(id);
        if (relativePath == null) return NotFound("Файл не найден.");

        var fullPath = Path.Combine(_env.WebRootPath, relativePath.TrimStart('/'));
        if (!System.IO.File.Exists(fullPath)) return NotFound("Файл не найден.");

        var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read);
        var fileName = Path.GetFileName(fullPath);
        return File(stream, "application/octet-stream", fileName);
    }

    [HttpPost]
    public async Task<IActionResult> Approve(Guid id)
    {
        var report = await _reportService.GetReportByIdAsync(id);
        if (report == null) return NotFound();

        if (!Request.Form.ContainsKey("confirm"))
        {
            ViewBag.Report = report;
            return View("ConfirmApproval");
        }

        var result = await _reportService.TryApproveReportAsync(id);
        if (!result.IsSuccess)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        TempData["Message"] = "Доклад одобрен.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Rollback(Guid id)
    {
        var report = await _reportService.GetReportByIdAsync(id);
        if (report == null) return NotFound();

        if (!Request.Form.ContainsKey("confirm"))
        {
            ViewBag.Report = report;
            return View("ConfirmRollback");
        }

        var result = await _reportService.TryRollbackReportAsync(id);
        if (!result.IsSuccess)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        TempData["Message"] = "Статус доклада откачен.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Reject(Guid id)
    {
        var report = await _reportService.GetReportByIdAsync(id);
        if (report == null) return NotFound();

        return View(report);
    }

    [HttpPost]
    public async Task<IActionResult> Reject(Guid id, string comment)
    {
        var result = await _reportService.TryRejectReportAsync(id, comment);
        if (!result.IsSuccess)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        TempData["Message"] = "Доклад отклонен успешно с комментариями.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> ApproveExtendedThesis(Guid id)
    {
        var result = await _reportService.TryApproveExtendedThesisAsync(id);
        if (!result.IsSuccess)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        TempData["Message"] = "Расширенный тезис одобрен.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> RejectExtendedThesis(Guid id, string comment)
    {
        var result = await _reportService.TryRejectExtendedThesisAsync(id, comment);
        if (!result.IsSuccess)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        TempData["Message"] = "Расширенный тезис отклонен с комментариями.";
        return RedirectToAction(nameof(Index));
    }
}
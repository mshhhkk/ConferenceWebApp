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

        await _reportService.ApproveReportAsync(id);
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

        await _reportService.RollbackReportAsync(id);
        return RedirectToAction(nameof(Index));
    }
    [HttpGet]
    public async Task<IActionResult> Reject(Guid id)
    {
        var report = await _reportService.GetReportByIdAsync(id);
        if (report == null) return NotFound();


        return View(id);
    }


    [HttpPost]
    public async Task<IActionResult> Reject(Guid id, string comment)
    {
        var report = await _reportService.GetReportByIdAsync(id);
        if (report == null) return NotFound();

        await _reportService.RejectReportAsync(id, comment);

        TempData["Message"] = "Доклад отклонен успешно с комментариями.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> ApproveExtendedThesis(Guid id)
    {
        var report = await _reportService.GetReportByIdAsync(id);
        if (report == null) return NotFound();

        await _reportService.ApproveExtendedThesisAsync(id);  // Одобряем расширенный тезис

        TempData["Message"] = "Расширенный тезис одобрен.";
        return RedirectToAction(nameof(Index));  // Перенаправляем обратно на список отчетов
    }

    [HttpPost]
    public async Task<IActionResult> RejectExtendedThesis(Guid id, string comment)
    {
        var report = await _reportService.GetReportByIdAsync(id);
        if (report == null) return NotFound();

        await _reportService.RejectExtendedThesisAsync(id, comment);  // Отклоняем расширенный тезис с комментарием

        TempData["Message"] = "Расширенный тезис отклонен с комментариями.";
        return RedirectToAction(nameof(Index));
    }
}

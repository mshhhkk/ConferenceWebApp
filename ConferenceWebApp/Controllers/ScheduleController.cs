using ConferenceWebApp.Application.Interfaces.Services;
using ConferenceWebApp.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ConferenceWebApp.Controllers;

public class ScheduleController(
    IUserProfileService userProfileService,
    IScheduleService scheduleService,
    ILogger<ScheduleController> logger) : BaseController(userProfileService, logger)
{
    private readonly IScheduleService _scheduleService = scheduleService;

    public async Task<IActionResult> Index()
    {
        var groupedSchedules = await _scheduleService.GetAllGroupedSchedules();
        return View(groupedSchedules);
    }
}
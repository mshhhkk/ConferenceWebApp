using ConferenceWebApp.Application.DTOs.CommiteeDTOs;
using ConferenceWebApp.Application.Interfaces.Services;
using ConferenceWebApp.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ConferenceWebApp.Controllers;

public class HomeController(
    IUserProfileService userProfileService,
    ICommitteeService committeeService,
    ILogger<HomeController> logger) : BaseController(userProfileService, logger)
{
    private readonly ICommitteeService _committeeService = committeeService;
    private readonly ILogger<HomeController> _logger = logger;

    public async Task<IActionResult> Index()
    {
        ViewBag.Message = TempData["Error"];
        var result = await _committeeService.GetAllAsync();
        if (!result.IsSuccess)
        {
            TempData["Error"] = result.ErrorMessage;
            return View(new List<CommitteeDTO>());
        }
        return View(result.Value);
    }
}

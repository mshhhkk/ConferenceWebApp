using ConferenceWebApp.Application.DTOs.CommiteeDTOs;
using ConferenceWebApp.Application.Interfaces.Services;
using ConferenceWebApp.Controllers;
using ConferenceWebApp.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

public class CommitteeController(
    ICommitteeService committeeService,
    IUserProfileService userProfileService,
    ILogger<CommitteeController> logger) : BaseController(userProfileService, logger)
{
    private readonly ICommitteeService _committeeService = committeeService;

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var result = await _committeeService.GetAllAsync();

        if (!result.IsSuccess)
        {
            ViewBag.Message = result.ErrorMessage;
            return View(new List<CommitteeDTO>());
        }

        return View(result.Value);
    }
}
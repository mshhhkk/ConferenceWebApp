using ConferenceWebApp.Application.Interfaces.Services;
using ConferenceWebApp.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ConferenceWebApp.Controllers;

public class AboutController(IUserProfileService userProfileService, ILogger<AboutController> logger) : BaseController(userProfileService, logger)
{
    public IActionResult Index() => View();
}
using ConferenceWebApp.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace ConferenceWebApp.Controllers;

public class AboutController(IUserProfileService userProfileService) : BaseController(userProfileService)
{
    public IActionResult Index()
    {
        return View();
    }

}
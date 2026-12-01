using ConferenceWebApp.Application.Interfaces.Services;
using ConferenceWebApp.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ConferenceWebApp.Controllers;

public class ArchiveController(IUserProfileService userProfileService, ILogger<ArchiveController> logger) : BaseController(userProfileService, logger)
{
    public IActionResult Index()
    {
        var model = new ArchiveModel
        {
            ArchiveYears =
        [
            new ArchiveYear
            {
                Year = 2024,
                ProgramUrl = "/files/2024_program.pdf",
                Volume1Url = "/files/2024_volume1.pdf",
                Volume2Url = "/files/2024_volume2.pdf",
                PhotosUrl = "/files/2024_photos.zip"
            },
            new ArchiveYear
            {
                Year = 2023,
                ProgramUrl = "/files/2024_program.pdf",
                Volume1Url = "/files/2024_volume1.pdf",
                Volume2Url = "/files/2024_volume2.pdf",
                PhotosUrl = "/files/2024_photos.zip"
            },
        ]
        };
        return View(model);
    }

}
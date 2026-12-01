using ConferenceWebApp.Application.DTOs.AuthDTOs;
using ConferenceWebApp.Application.DTOs.PersonalAccountDTOs;
using ConferenceWebApp.Application.Interfaces.Services;
using ConferenceWebApp.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;
using System.Runtime.CompilerServices;
using System.Security.Claims;

namespace ConferenceWebApp.Controllers;

public abstract class BaseController(
    IUserProfileService userProfileService,
    ILogger logger) : Controller
{
    private readonly IUserProfileService _userProfileService = userProfileService;
    protected readonly ILogger Logger = logger;
    public override async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next)
    {
        if (!HttpContext.Items.ContainsKey("AuthStatus"))
        {
            var authStatus = await BuildAuthStatusAsync();
            HttpContext.Items["AuthStatus"] = authStatus;
            ViewBag.AuthStatus = authStatus;
        }
        else
        {
            ViewBag.AuthStatus = HttpContext.Items["AuthStatus"];
        }

        await next();
    }

    private async Task<AuthStatusDTO> BuildAuthStatusAsync()
    {
        var isAuthenticated = User.Identity?.IsAuthenticated ?? false;
        var username = string.Empty;

        if (isAuthenticated)
        {
            var email = User.Identity?.Name;
            if (!string.IsNullOrEmpty(email))
            {
                username = await _userProfileService.GetUserNameByEmailAsync(email);
            }
        }

        return new AuthStatusDTO
        {
            IsAuthenticated = isAuthenticated,
            UserName = username
        };
    }

    protected IActionResult? RequireUserId(out Guid userId)
    {
        var id = CurrentUserId;
        if (id is null)
        {
            Logger.LogWarning(
                "Unauthorized access attempt: Controller={Controller}, Path={Path}",
                GetType().Name.Replace("Controller", ""),
                HttpContext.Request.Path);
            userId = Guid.Empty;
            return RedirectToAction("Login", "Auth");
        }
        userId = id.Value;
        return null;
    }

    protected bool ValidateModelState(object dto, [CallerMemberName] string action = "")
    {
        if (ModelState.IsValid) return true;

        var errors = string.Join("; ", ModelState.Values
            .SelectMany(v => v.Errors)
            .Select(e => e.ErrorMessage));

        Logger.LogWarning(
            "Invalid model: Controller={Controller}, Action={Action}, DTO={DtoType}, Errors={Errors}",
            GetType().Name.Replace("Controller", ""),
            action,
            dto.GetType().Name,
            errors);

        return false;
    }
    protected UserProfileDTO? GetUserProfileFromSession()
    {
        var json = HttpContext.Session.GetString("UserProfile");
        if (string.IsNullOrEmpty(json)) return null;
        return JsonConvert.DeserializeObject<UserProfileDTO>(json);
    }
    protected Guid? CurrentUserId
    {
        get
        {
            if (User.Identity?.IsAuthenticated != true) return null;
            var id = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(id, out var guid) ? guid : null;
        }
    }
}
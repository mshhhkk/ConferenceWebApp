using ConferenceWebApp.Application.DTOs.AuthDTOs;
using ConferenceWebApp.Application.Interfaces.Services;
using ConferenceWebApp.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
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

    /// <summary>
    /// Унифицированная проверка авторизации.
    /// </summary>
    protected async Task<(Guid? userId, IActionResult? redirect)> GetCurrentUserIdAsync(
        UserManager<User> userManager,
        [CallerMemberName] string action = "")
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null)
        {
            Logger.LogWarning(
                "Unauthorized access attempt: Controller={Controller}, Action={Action}, Path={Path}",
                GetType().Name.Replace("Controller", ""),
                action,
                HttpContext.Request.Path);
            return (null, RedirectToAction("Login", "Auth"));
        }
        return (user.Id, null);
    }

    /// <summary>
    /// Унифицированная проверка ModelState.
    /// </summary>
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

    /// <summary>
    /// Текущий UserId из Claims (без запроса в БД).
    /// </summary>
    protected Guid? CurrentUserId
    {
        get
        {
            var id = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(id, out var guid) ? guid : null;
        }
    }
}
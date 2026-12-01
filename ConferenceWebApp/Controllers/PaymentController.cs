using ConferenceWebApp.Application.DTOs.PersonalAccountDTOs;
using ConferenceWebApp.Application.Interfaces.Services;
using ConferenceWebApp.Domain.Entities;
using ConferenceWebApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace ConferenceWebApp.Controllers;

[Authorize]
public class PaymentController(
    IPaymentService paymentService,
    IUserProfileService userProfileService,
    ILogger<PaymentController> logger) : BaseController(userProfileService, logger)
{
    private readonly IPaymentService _paymentService = paymentService;

    public async Task<IActionResult> Index()
    {
        if (RequireUserId(out var userId) is { } redirect) return redirect;

        var userProfileJson = HttpContext.Session.GetString("UserProfile");
        if (string.IsNullOrEmpty(userProfileJson))
        {
            return RedirectToAction("Login", "Auth");
        }

        var userProfile = JsonConvert.DeserializeObject<UserProfileDTO>(userProfileJson);
        if (userProfile == null)
        {
            TempData["Error"] = "Не удалось загрузить профиль пользователя.";
            return RedirectToAction("Login", "Auth");
        }


        var resultReceipt = await _paymentService.GetReceiptByUserIdAsync(userId);
        if (!resultReceipt.IsSuccess)
        {
            TempData["Error"] = resultReceipt.ErrorMessage;
            return View(new ReceiptFileViewModel
            {
                UserProfile = userProfile,
                ReceiptFile = new ReceiptFileDTO()
            });
        }

        var vm = new ReceiptFileViewModel
        {
            UserProfile = userProfile,
            ReceiptFile = resultReceipt.Value
        };
        return View(vm);
    }

    [ValidateAntiForgeryToken]
    [HttpPost]
    public async Task<IActionResult> UploadReceipt(ReceiptUploadDTO model)
    {
        if (RequireUserId(out var userId) is { } redirect) return redirect;

        if (model?.Receipt == null || model.Receipt.Length == 0)
        {
            TempData["Error"] = "Файл чека не выбран.";
            return RedirectToAction("Index");
        }

        var result = await _paymentService.UploadReceiptAsync(userId, model.Receipt);

        if (!result.IsSuccess)
        {
            TempData["Error"] = result.ErrorMessage;
        }
        else
        {
            TempData["Success"] = "Чек успешно загружен";
        }

        return RedirectToAction("Index");
    }

    public async Task<IActionResult> DownloadReceipt()
    {
        if (RequireUserId(out var userId) is { } redirect) return redirect;

        var result = await _paymentService.DownloadReceiptAsync(userId);
        if (!result.IsSuccess)
        {
            TempData["Error"] = result.ErrorMessage;
            return RedirectToAction("Index");
        }

        return File(result.Value.FileStream, result.Value.ContentType, result.Value.FileName);
    }
}

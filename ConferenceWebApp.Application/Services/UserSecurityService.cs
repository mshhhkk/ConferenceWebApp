using ConferenceWebApp.Application.Interfaces.Repositories;
using ConferenceWebApp.Application.Interfaces.Services;
using ConferenceWebApp.Domain;
using ConferenceWebApp.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace ConferenceWebApp.Application.Services;
public class UserSecurityService(
    UserManager<User> userManager,
    IEmailSender emailSender,
    IUserProfileRepository userProfileRepository,
    ILogger<UserSecurityService> logger) : IUserSecurityService
{
    private readonly IEmailSender _emailSender = emailSender;
    private readonly UserManager<User> _userManager = userManager;
    private readonly IUserProfileRepository _userProfileRepository = userProfileRepository;
    private readonly ILogger<UserSecurityService> _logger = logger;

    public async Task<Result> ChangePasswordAsync(Guid userId, string currentPassword, string newPassword)
    {
        _logger.PasswordChangeRequested(userId);

        try
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
            {
                _logger.PasswordChangeUserNotFound(userId);
                return Result.Failure("Пользователь не найден.");
            }

            var result = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                _logger.PasswordChangeFailed(userId, errors);
                return Result.Failure(errors);
            }

            _logger.PasswordChanged(userId);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.PasswordChangeFailed(userId, ex.Message);
            return Result.Failure("Ошибка смены пароля.");
        }
    }

    public async Task<Result> DeleteAccountAsync(Guid userId)
    {
        _logger.AccountDeletionRequested(userId);

        try
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
            {
                _logger.AccountDeletionUserNotFound(userId);
                return Result.Failure("Пользователь не найден.");
            }

            var userProfile = await _userProfileRepository.GetByUserIdAsync(userId);

            if (userProfile != null)
            {
                await _userProfileRepository.DeleteAsync(userProfile);
                _logger.AccountProfileDeleted(userId);
            }
            else
            {
                _logger.AccountProfileMissing(userId);
            }

            var result = await _userManager.DeleteAsync(user);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                _logger.AccountDeletionFailed(userId, new Exception(errors));
                return Result.Failure(errors);
            }

            _logger.AccountDeleted(userId);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.AccountDeletionFailed(userId, ex);
            return Result.Failure("Ошибка удаления аккаунта.");
        }
    }

    public async Task<Result> SendPasswordRecoveryAsync(string email, string baseUrl)
    {
        _logger.PasswordRecoveryRequested(email);

        try
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user is null || !(await _userManager.IsEmailConfirmedAsync(user)))
            {
                _logger.PasswordRecoverySent(email);
                return Result.Success();
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            var link = $"{baseUrl.TrimEnd('/')}/UserSecurity/ResetPassword" +
                       $"?userId={Uri.EscapeDataString(user.Id.ToString())}" +
                       $"&token={Uri.EscapeDataString(token)}";

            var html = $"<p>Reset link: {link}</p>";

            await _emailSender.SendAsync(email, "Reset password", html);

            _logger.PasswordRecoverySent(email);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.PasswordRecoveryFailed(email, ex);
            return Result.Success();
        }
    }

    public async Task<Result> ResetPasswordAsync(string userId, string token, string newPassword)
    {
        try
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return Result.Failure("Пользователь не найден.");

            var res = await _userManager.ResetPasswordAsync(user, token, newPassword);
            if (!res.Succeeded)
                return Result.Failure(string.Join("; ", res.Errors.Select(e => e.Description)));

            _logger.PasswordResetSuccess(userId);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.PasswordRecoveryFailed(userId, ex);
            return Result.Failure("Ошибка сброса пароля.");
        }
    }
}
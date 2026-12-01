using ConferenceWebApp.Application.DTOs.AuthDTOs;
using ConferenceWebApp.Application.Interfaces.ServiceOrchestrators;
using ConferenceWebApp.Application.Interfaces.Services;
using ConferenceWebApp.Application.Results;
using Microsoft.Extensions.Logging;

namespace ConferenceWebApp.Application.Services.Orchestrators;

public sealed class AuthenticationOrchestrator(
    IAuthService authService,
    IReportLinkingService linkingService,
    IUserProfileService userProfileService,
    ILogger<AuthenticationOrchestrator> logger) : IAuthenticationOrchestrator
{
    public async Task<Result<LoginCompletionResult>> CompleteTwoFactorLoginAsync(Verify2SADTO dto, CancellationToken ct = default)
    {
        logger.LogInformation("2FA login started. Email={Email}", dto.Email);

        var verifyResult = await authService.VerifyTwoStepsAuthAsync(dto);
        if (!verifyResult.IsSuccess)
        {
            logger.LogWarning("2FA login failed. Email={Email}, Reason={Reason}", dto.Email, verifyResult.ErrorMessage);
            return Result<LoginCompletionResult>.Failure(verifyResult.ErrorMessage!);
        }

        var userId = verifyResult.Value.Id;

        var profileResult = await userProfileService.GetByUserIdAsync(userId);
        if (!profileResult.IsSuccess)
        {
            logger.LogError("2FA login: failed to load user profile. UserId={UserId}, Error={Error}", userId, profileResult.ErrorMessage);
            return Result<LoginCompletionResult>.Failure(profileResult.ErrorMessage!);
        }

        logger.LogInformation("2FA login completed. UserId={UserId}, Email={Email}", userId, dto.Email);

        return Result<LoginCompletionResult>.Success(new LoginCompletionResult(userId, dto.Email, profileResult.Value));
    }

    public async Task<Result<EmailConfirmationResult>> ConfirmEmailAndOnboardAsync(Guid userId, string token, CancellationToken ct = default)
    {
        logger.LogInformation("Email confirmation started. UserId={UserId}", userId);

        var confirmResult = await authService.ConfirmEmailAsync(userId, token);
        if (!confirmResult.IsSuccess)
        {
            logger.LogWarning("Email confirmation failed. UserId={UserId}, Reason={Reason}", userId, confirmResult.ErrorMessage);
            return Result<EmailConfirmationResult>.Failure(confirmResult.ErrorMessage!);
        }

        var reportsAdded = 0;
        try
        {
            var bindingResult = await linkingService.BindReportByUserIdAsync(userId, confirmResult.Value);
            reportsAdded = bindingResult.Added;
            logger.LogInformation("Report binding completed. UserId={UserId}, Added={Added}", userId, reportsAdded);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Report binding failed (non-fatal). UserId={UserId}", userId);
        }

        var profileResult = await userProfileService.GetByUserIdAsync(userId);
        if (!profileResult.IsSuccess)
        {
            logger.LogError("Email confirmation: failed to load user profile. UserId={UserId}, Error={Error}", userId, profileResult.ErrorMessage);
            return Result<EmailConfirmationResult>.Failure(profileResult.ErrorMessage!);
        }

        logger.LogInformation("Email confirmation completed. UserId={UserId}, ReportsAdded={Added}", userId, reportsAdded);

        return Result<EmailConfirmationResult>.Success(new EmailConfirmationResult(userId, reportsAdded, profileResult.Value));
    }
}
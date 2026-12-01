using ConferenceWebApp.Application.DTOs.PersonalAccountDTOs;
using ConferenceWebApp.Application.Interfaces.ServiceOrchestrators;
using ConferenceWebApp.Application.Interfaces.Services;
using ConferenceWebApp.Application.Results;
using Microsoft.Extensions.Logging;

namespace ConferenceWebApp.Application.Orchestrators;

public sealed class PersonalAccountOrchestrator(
    IPersonalAccountService personalAccountService,
    IUserProfileService userProfileService,
    IReportLinkingService linkingService,
    IAuthService authService,
    ILogger<PersonalAccountOrchestrator> logger) : IPersonalAccountOrchestrator
{
    public async Task<Result<ProfileUpdateResult>> UpdateProfileAndBindReportsAsync(Guid userId, EditUserDTO dto, CancellationToken ct = default)
    {
        logger.LogInformation("Profile update started. UserId={UserId}", userId);

        var updateResult = await personalAccountService.UpdateProfileAsync(userId, dto);
        if (!updateResult.IsSuccess)
        {
            logger.LogWarning("Profile update failed. UserId={UserId}, Reason={Reason}", userId, updateResult.ErrorMessage);
            return Result<ProfileUpdateResult>.Failure(updateResult.ErrorMessage!);
        }

        var profileResult = await userProfileService.GetByUserIdAsync(userId);
        if (!profileResult.IsSuccess)
        {
            logger.LogError("Profile updated but reload failed. UserId={UserId}, Error={Error}", userId, profileResult.ErrorMessage);
            return Result<ProfileUpdateResult>.Failure(profileResult.ErrorMessage!);
        }

        var reportsAdded = 0;
        try
        {
            var bindResult = await linkingService.BindByNameAsync(userId, dto.LastName, dto.FirstName, dto.MiddleName, ct);
            reportsAdded = bindResult.Added;
            logger.LogInformation("Report binding completed. UserId={UserId}, Added={Added}", userId, reportsAdded);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Report binding failed (non-fatal). UserId={UserId}", userId);
        }

        logger.LogInformation("Profile update completed. UserId={UserId}, ReportsAdded={Added}", userId, reportsAdded);

        return Result<ProfileUpdateResult>.Success(new ProfileUpdateResult(profileResult.Value, reportsAdded));
    }

    public async Task<Result> DeleteAccountAndLogoutAsync(Guid userId, CancellationToken ct = default)
    {
        logger.LogInformation("Account deletion started. UserId={UserId}", userId);

        var deleteResult = await personalAccountService.DeleteAccountAsync(userId);
        if (!deleteResult.IsSuccess)
        {
            logger.LogWarning("Account deletion failed. UserId={UserId}, Reason={Reason}", userId, deleteResult.ErrorMessage);
            return Result.Failure(deleteResult.ErrorMessage!);
        }

        await authService.LogoutAsync();

        logger.LogInformation("Account deleted and user logged out. UserId={UserId}", userId);

        return Result.Success();
    }
}
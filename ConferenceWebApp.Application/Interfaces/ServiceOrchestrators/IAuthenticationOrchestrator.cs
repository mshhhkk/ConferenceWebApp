using ConferenceWebApp.Application.DTOs.AuthDTOs;
using ConferenceWebApp.Application.Results;

namespace ConferenceWebApp.Application.Interfaces.ServiceOrchestrators;

public interface IAuthenticationOrchestrator
{
    Task<Result<LoginCompletionResult>> CompleteTwoFactorLoginAsync(
        Verify2SADTO dto,
        CancellationToken ct = default);

    Task<Result<EmailConfirmationResult>> ConfirmEmailAndOnboardAsync(
        Guid userId,
        string token,
        CancellationToken ct = default);
}
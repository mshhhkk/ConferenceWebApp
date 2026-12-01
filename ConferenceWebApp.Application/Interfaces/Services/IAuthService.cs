using ConferenceWebApp.Application.DTOs.AuthDTOs;
using ConferenceWebApp.Domain.Entities;

namespace ConferenceWebApp.Application.Interfaces.Services;

public interface IAuthService
{
    Task<Result> RegisterAsync(RegisterDTO dto);

    Task<Result<string>> ConfirmEmailAsync(Guid userId, string token);

    Task<Result> SendTwoStepCodeAsync(LoginDTO dto);

    Task<Result<User>> VerifyTwoStepsAuthAsync(Verify2SADTO dto);

    Task<Result> ResendConfirmationEmailAsync(string email);

    Task<Result> LogoutAsync();
}
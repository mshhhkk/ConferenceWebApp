using ConferenceWebApp.Application.DTOs.PersonalAccountDTOs;
using ConferenceWebApp.Application.Results;

namespace ConferenceWebApp.Application.Interfaces.ServiceOrchestrators;

public interface IPersonalAccountOrchestrator
{
    Task<Result<ProfileUpdateResult>> UpdateProfileAndBindReportsAsync(Guid userId, EditUserDTO dto, CancellationToken ct = default);
    Task<Result> DeleteAccountAndLogoutAsync(Guid userId, CancellationToken ct = default);
}


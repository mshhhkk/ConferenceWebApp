using ConferenceWebApp.Application.DTOs.PersonalAccountDTOs;

namespace ConferenceWebApp.Application.Results;

public sealed record LoginCompletionResult(Guid UserId, string Email, UserProfileDTO UserProfile);

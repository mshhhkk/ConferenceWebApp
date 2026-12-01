using ConferenceWebApp.Application.DTOs.PersonalAccountDTOs;

namespace ConferenceWebApp.Application.Results;

public sealed record EmailConfirmationResult(Guid UserId, int ReportsAdded, UserProfileDTO UserProfile); 

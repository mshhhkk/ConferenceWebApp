using ConferenceWebApp.Application.DTOs.Admin;
using ConferenceWebApp.Application.DTOs.PersonalAccountDTOs;
using ConferenceWebApp.Application.Interfaces.Repositories;
using ConferenceWebApp.Application.Interfaces.Services;
using ConferenceWebApp.Domain;
using ConferenceWebApp.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace ConferenceWebApp.Application.Services;

public class UserProfileService(
    IUserProfileRepository userProfileRepository,
    ILogger<UserProfileService> logger)
    : IUserProfileService
{
    private readonly IUserProfileRepository _userProfileRepository = userProfileRepository;
    private readonly ILogger<UserProfileService> _logger = logger;

    public async Task<Result<UserProfileDTO>> GetByUserIdAsync(Guid userId)
    {
        _logger.UserProfileRequested(userId);

        var userProfile = await _userProfileRepository.GetByUserIdAsync(userId);

        if (userProfile is null)
        {
            _logger.UserProfileNotFound(userId.ToString());
            return Result<UserProfileDTO>.Failure("Профиль не найден");
        }

        return Result<UserProfileDTO>.Success(new UserProfileDTO
        {
            FullName = $"{userProfile.LastName} {userProfile.FirstName} {userProfile.MiddleName}".Trim(),
            Email = userProfile.User?.Email ?? string.Empty,
            PhoneNumber = userProfile.PhoneNumber ?? string.Empty,
            BirthDate = userProfile.BirthDate.ToString(),
            Organization = userProfile.Organization ?? string.Empty,
            Specialization = userProfile.Specialization ?? string.Empty,
            PhotoUrl = userProfile.PhotoUrl!,
            ParticipantType = userProfile.ParticipantType,
            Status = userProfile.Status,
            IsApprovedAnyReports = userProfile.ApprovalStatus > UserApprovalStatus.None,
            IsExtendedThesisApproved = userProfile.ApprovalStatus == UserApprovalStatus.ExtendedThesisApproved
        });
    }

    public async Task<Result<AdminEditUserDTO>> AdminGetByUserIdAsync(Guid userId)
    {
        _logger.AdminUserProfileRequested(userId);

        var userProfile = await _userProfileRepository.GetByUserIdAsync(userId);

        if (userProfile is null)
        {
            _logger.AdminUserProfileNotFound(userId);
            return Result<AdminEditUserDTO>.Failure("Профиль не найден");
        }

        return Result<AdminEditUserDTO>.Success(new AdminEditUserDTO
        {
            LastName = userProfile.LastName,
            FirstName = userProfile.FirstName,
            MiddleName = userProfile.MiddleName,
            PhoneNumber = userProfile.PhoneNumber ?? string.Empty,
            BirthDate = (DateOnly)userProfile.BirthDate,
            Organization = userProfile.Organization ?? string.Empty,
            Specialization = userProfile.Specialization ?? string.Empty,
            Status = userProfile.Status,
            Position = userProfile.Position,
            Degree = userProfile.Degree,
            ParticipantType = userProfile.ParticipantType,
            ApprovalStatus = userProfile.ApprovalStatus
        });
    }
    public async Task<string> GetUserNameByEmailAsync(string email)
    {
        var user = await _userProfileRepository.GetUserProfileByEmail(email);

        if (user is null)
        {
            _logger.UserProfileByEmailNotFound(email);
            throw new Exception("Пользователь не найден");
        }

        var username = $"{user.LastName} {user.FirstName[0]}.";
        _logger.UserNameByEmailResolved(email, username);

        return username;
    }

    public async Task<Result<List<AdminUserProfileDTO>>> GetAllAsync()
    {
        _logger.AllUserProfilesRequested();

        var users = await _userProfileRepository.GetAllAsync();

        if (users is null || users.Count == 0)
        {
            _logger.UserProfilesEmpty();
            return Result<List<AdminUserProfileDTO>>.Failure("Нет пользователей в базе данных.");
        }

        var result = users.Select(user => new AdminUserProfileDTO
        {
            UserId = user.UserId,
            FullName = $"{user.FirstName} {user.LastName} {user.MiddleName}".Trim(),
            BirthDate = user.BirthDate.ToString(),
            Organization = user.Organization!,
            Specialization = user.Specialization!,
            PhoneNumber = user.PhoneNumber!,
            Status = user.Status,
            Position = user.Position,
            Degree = user.Degree,
            ParticipantType = user.ParticipantType,
            ApprovalStatus = user.ApprovalStatus
        }).ToList();

        _logger.UserProfilesLoaded(result.Count);

        return Result<List<AdminUserProfileDTO>>.Success(result);
    }
}
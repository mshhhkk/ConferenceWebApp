using ConferenceWebApp.Application;
using ConferenceWebApp.Application.DTOs.Admin;
using ConferenceWebApp.Application.DTOs.PersonalAccountDTOs;
using ConferenceWebApp.Application.Interfaces.Repositories;
using ConferenceWebApp.Application.Interfaces.Services;
using ConferenceWebApp.Domain;
using ConferenceWebApp.Domain.Entities;
using ConferenceWebApp.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace ConferenceWebApp.Application.Services;
public class PersonalAccountService(
    IUserProfileRepository userProfileRepository,
    IReportsRepository reportsRepository,
    IFileService fileService,
    ILogger<PersonalAccountService> logger) : IPersonalAccountService
{
    private const long MaxPhotoSize = 5 * 1024 * 1024;
    private static readonly string[] AllowedPhotoTypes = ["image/jpeg", "image/png", "image/gif"];
    private const string DefaultPhotoPath = "/images/user.svg";

    private readonly IUserProfileRepository _userProfileRepository = userProfileRepository;
    private readonly IReportsRepository _reportsRepository = reportsRepository;
    private readonly IFileService _fileService = fileService;
    private readonly ILogger<PersonalAccountService> _logger = logger;

    public async Task<Result<EditUserDTO>> GetProfileToEditByUserIdAsync(Guid userId)
    {
        try
        {
            _logger.ProfileEditRequested(userId);

            var userProfile = await _userProfileRepository.GetByUserIdAsync(userId);
            if (userProfile == null)
            {
                _logger.UserProfileNotFound(userId.ToString());
                return Result<EditUserDTO>.Failure("Профиль пользователя не найден");
            }

            var dto = new EditUserDTO
            {
                FirstName = userProfile.FirstName,
                LastName = userProfile.LastName,
                MiddleName = userProfile.MiddleName,
                PhoneNumber = userProfile.PhoneNumber,
                BirthDate = new DateOnly(1970, 1, 1),
                Specialization = userProfile.Specialization,
                Organization = userProfile.Organization,
                PhotoUrl = userProfile.PhotoUrl,
                Degree = userProfile.Degree,
                Position = userProfile.Position
            };

            _logger.ProfileEditLoaded(userId);
            return Result<EditUserDTO>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.ProfileEditFailed(userId, ex);
            return Result<EditUserDTO>.Failure($"Ошибка при получении профиля: {ex.Message}");
        }
    }

    public async Task<Result> UpdateProfileAsync(Guid userId, EditUserDTO dto)
    {
        try
        {
            _logger.ProfileUpdateStarted(userId);

            var userProfile = await _userProfileRepository.GetByUserIdAsync(userId);
            if (userProfile == null)
            {
                _logger.UserProfileNotFound(userId.ToString());
                return Result.Failure("Профиль пользователя не найден");
            }

            if (userProfile.PhotoUrl == DefaultPhotoPath && dto.RemovePhoto)
            {
                _logger.DefaultPhotoRemoveAttempt(userId);
                return Result.Failure("Невозможно удалить дефолтное фото.");
            }

            userProfile.FirstName = dto.FirstName!;
            userProfile.LastName = dto.LastName!;
            userProfile.MiddleName = dto.MiddleName;
            userProfile.PhoneNumber = dto.PhoneNumber;
            userProfile.BirthDate = new DateOnly(1970, 1, 1);
            userProfile.Organization = dto.Organization;
            userProfile.Specialization = dto.Specialization;
            userProfile.Degree = dto.Degree;

            bool wasStudent = userProfile.Position == Position.Student;
            userProfile.Position = dto.Position;

            if (dto.RemovePhoto)
            {
                _logger.PhotoRemovalStarted(userId);
                HandlePhotoRemoval(userProfile);
            }
            else if (dto.Photo != null)
            {
                userProfile.PhotoUrl = await _fileService.UpdateFileAsync(
                    dto.Photo!,
                    userProfile.PhotoUrl!,
                    "uploads",
                    AllowedPhotoTypes,
                    MaxPhotoSize);

                _logger.PhotoUpdated(userId, userProfile.PhotoUrl);
            }

            await _userProfileRepository.UpdateAsync(userProfile);
            _logger.ProfileUpdated(userId);

            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.ProfileUpdateFailed(userId, ex);
            return Result.Failure($"Ошибка при обновлении профиля: {ex.Message}");
        }
    }

    private void HandlePhotoRemoval(UserProfile userProfile)
    {
        var path = userProfile.PhotoUrl;

        if (!string.IsNullOrWhiteSpace(path) &&
            !path.Equals(DefaultPhotoPath, StringComparison.OrdinalIgnoreCase))
        {
            try
            {
                _fileService.DeleteFile(path);
            }
            catch (Exception ex)
            {
                _logger.ReportFileDeleteFailed(path, userProfile.UserId, ex);
            }
        }

        userProfile.PhotoUrl = DefaultPhotoPath;
    }

    public async Task<Result<InvitationDTO>> GenerateInvitationAsync(Guid userId)
    {
        try
        {
            _logger.InvitationGenerationStarted(userId);

            var profile = await _userProfileRepository.GetByUserIdAsync(userId);
            if (profile is null)
                return Result<InvitationDTO>.Failure("Профиль пользователя не найден");

            var reports = await _reportsRepository.GetApprovedReportsByUserIdAsync(userId);

            var list = reports.Select(r => new InvitationReportDTO
            {
                Title = r.ReportTheme ?? "(без названия)",
                WorkTypeText = r.WorkType.ToString(),
                SectionText = EnumDescriptionGetter.Handle(r.Section)
            }).ToList();

            var dto = new InvitationDTO
            {
                Reports = list,
                IsStudent = profile.Position == Position.Student
            };

            _logger.InvitationGenerated(userId, list.Count);
            return Result<InvitationDTO>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.InvitationFailed(userId, ex);
            return Result<InvitationDTO>.Failure("Не удалось сформировать приглашение.");
        }
    }

    public async Task<Result> AdminUpdateProfileAsync(Guid userId, AdminEditUserDTO dto)
    {
        try
        {
            _logger.AdminProfileUpdateStarted(userId);

            var user = await _userProfileRepository.GetByUserIdAsync(userId);
            if (user == null)
            {
                _logger.AdminUserNotFound(userId);
                return Result.Failure("Пользователь не найден.");
            }

            user.FirstName = dto.FirstName ?? user.FirstName;
            user.LastName = dto.LastName ?? user.LastName;
            user.MiddleName = dto.MiddleName ?? user.MiddleName;

            await _userProfileRepository.UpdateAsync(user);

            _logger.AdminProfileUpdated(userId);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.AdminProfileUpdateFailed(userId, ex);
            return Result.Failure("Ошибка при обновлении профиля.");
        }
    }

    public async Task<Result> DeleteAccountAsync(Guid userId)
    {
        try
        {
            _logger.AccountDeletionStarted(userId);

            var reports = await _reportsRepository.GetReportsByUserIdAsync(userId);

            int count = 0;

            foreach (var r in reports)
            {
                if (!string.IsNullOrWhiteSpace(r.FilePath))
                {
                    try { _fileService.DeleteFile(r.FilePath); }
                    catch (Exception ex)
                    {
                        _logger.ReportFileDeleteFailed(r.FilePath, r.Id, ex);
                    }
                }

                await _reportsRepository.DeleteReportAsync(r.Id);
                count++;
            }

            _logger.AccountReportsDeleted(count, userId);

            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.AccountDeletionFailed(userId, ex);
            return Result.Failure("Ошибка при удалении аккаунта.");
        }
    }
}
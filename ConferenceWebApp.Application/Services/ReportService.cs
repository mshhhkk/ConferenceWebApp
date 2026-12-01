using ConferenceWebApp.Application.DTOs.ReportsDTOs;
using ConferenceWebApp.Application.Interfaces.Repositories;
using ConferenceWebApp.Application.Interfaces.Services;
using ConferenceWebApp.Domain;
using ConferenceWebApp.Domain.Entities;
using ConferenceWebApp.Domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace ConferenceWebApp.Application.Services;

public class ReportService(
    IReportsRepository reportRepository,
    IFileService fileService,
    IUserProfileRepository userProfileRepository,
    ILogger<ReportService> logger) : IReportService
{
    private readonly IReportsRepository _reportRepository = reportRepository;
    private readonly IFileService _fileService = fileService;
    private readonly IUserProfileRepository _userProfileRepository = userProfileRepository;
    private readonly ILogger<ReportService> _logger = logger;

    private const long MaxFileSize = 50 * 1024 * 1024;
    private static readonly string[] AllowedExtensions = { ".doc", ".docx" };

    public async Task<Result<List<ReportDTO>>> GetReportsByUserIdAsync(Guid userId)
    {
        try
        {
            _logger.ReportsRequested(userId);

            var userProfile = await _userProfileRepository.GetByUserIdAsync(userId);
            if (userProfile is null || userProfile.Status == 0)
            {
                _logger.UserProfileNotFound(userId.ToString());
                return Result<List<ReportDTO>>.Failure("Пользователь не зарегистрирован на конференцию, заполните личную информацию");
            }

            var reports = await _reportRepository.GetReportsByUserIdAsync(userId);
            var list = reports.Select(ToReportDTO).ToList();

            _logger.ReportsLoaded(list.Count, userId);

            return Result<List<ReportDTO>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.ReportsLoadFailed(userId, ex);
            return Result<List<ReportDTO>>.Failure($"Ошибка при загрузке списка докладов: {ex.Message}");
        }
    }

    public async Task<Result<EditReportDTO>> GetReportForEditAsync(Guid reportId, Guid userId)
    {
        try
        {
            _logger.ReportRequested(reportId, userId);

            var report = await _reportRepository.GetReportByIdAsync(reportId);
            if (report == null)
            {
                _logger.ReportNotFound(reportId);
                return Result<EditReportDTO>.Failure("Доклад не найден");
            }

            if (report.UserId != userId && report.AuthorId != userId)
            {
                _logger.UnauthorizedReportAccess(reportId, userId);
                return Result<EditReportDTO>.Failure("Доступ к отчету запрещен");
            }

            if (report.Status >= ReportStatus.ThesisApproved)
            {
                _logger.ApprovedReportModificationAttempt(reportId);
                return Result<EditReportDTO>.Failure("Невозможно изменить утвержденный отчет");
            }

            return Result<EditReportDTO>.Success(ToEditReportDTO(report));
        }
        catch (Exception ex)
        {
            _logger.ReportUpdateFailed(reportId, userId, ex);
            return Result<EditReportDTO>.Failure($"Ошибка при получении доклада: {ex.Message}");
        }
    }

    public async Task<Result<List<EditReportDTO>>> GetReportsForEditAsync(Guid userId)
    {
        try
        {
            _logger.ReportsRequested(userId);

            var reports = await _reportRepository.GetReportsByUserIdAsync(userId);
            var list = reports.Select(ToEditReportDTO).ToList();

            _logger.ReportsLoaded(list.Count, userId);

            return Result<List<EditReportDTO>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.ReportsLoadFailed(userId, ex);
            return Result<List<EditReportDTO>>.Failure($"Ошибка при загрузке докладов: {ex.Message}");
        }
    }

    public async Task<Result> AddReportAsync(AddReportDTO dto, Guid userId)
    {
        try
        {
            _logger.ReportCreationStarted(userId, dto?.ReportTheme);

            var userProfile = await _userProfileRepository.GetByUserIdAsync(userId);

            if (userProfile is null)
            {
                return Result.Failure("Профиль не существует");
            }

            if (userProfile.Status < ParticipantStatus.ProfileCompleted)
            {
                _logger.IncompleteProfileReportCreation(userId);
                return Result.Failure("Невозможно добавить доклад без заполненной личной информации");
            }

            var fileValidation = ValidateFile(dto!.File);
            if (!fileValidation.IsSuccess)
            {
                _logger.FileValidationFailed(fileValidation.ErrorMessage ?? "Unknown");
                return fileValidation;
            }

            var filePath = await _fileService.SaveFileAsync(
                dto.File,
                "uploads",
                AllowedExtensions,
                MaxFileSize);

            var report = new Reports
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                ReportTheme = dto.ReportTheme!,
                Section = dto.Section,
                WorkType = dto.WorkType,
                FilePath = filePath,
                IsAuthor = true,
                AuthorId = userId,
                UploadedAt = DateTime.UtcNow,
                LastUpdatedAt = DateTime.UtcNow,
                Status = ReportStatus.SubmittedThesis,
                RejectionComment = string.Empty,
                TransferStatus = ReportTransferStatus.None
            };

            await _reportRepository.AddReportAsync(report);

            _logger.ReportCreated(report.Id, userId);

            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.ReportCreationFailed(userId, ex);
            return Result.Failure($"Ошибка при создании отчета: {ex.Message}");
        }
    }

    public async Task<Result> TryUpdateReportAsync(EditReportDTO dto, Guid userId)
    {
        try
        {
            _logger.ReportUpdateStarted(dto.Id, userId);

            var report = await _reportRepository.GetReportByIdAsync(dto.Id);
            if (report == null)
            {
                _logger.ReportNotFound(dto.Id);
                return Result.Failure("Доклад не найден");
            }

            if (report.UserId != userId && report.AuthorId != userId)
            {
                _logger.UnauthorizedReportAccess(dto.Id, userId);
                return Result.Failure("Доступ к отчету запрещен");
            }

            report.ReportTheme = dto.ReportTheme;
            report.Section = dto.Section;
            report.WorkType = dto.WorkType;
            report.LastUpdatedAt = DateTime.UtcNow;

            if (dto.File != null)
            {
                var fileValidation = ValidateFile(dto.File);
                if (!fileValidation.IsSuccess)
                {
                    _logger.FileValidationFailed(fileValidation.ErrorMessage ?? "Unknown");
                    return fileValidation;
                }

                report.FilePath = await _fileService.UpdateFileAsync(
                    dto.File,
                    report.FilePath,
                    "uploads",
                    AllowedExtensions,
                    MaxFileSize);
            }

            await _reportRepository.UpdateReportAsync(report);

            _logger.ReportUpdated(dto.Id, userId);

            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.ReportUpdateFailed(dto.Id, userId, ex);
            return Result.Failure($"Ошибка при обновлении отчета: {ex.Message}");
        }
    }

    public async Task<Result> DeleteReportAsync(Guid reportId, Guid userId)
    {
        try
        {
            _logger.ReportDeletionStarted(reportId, userId);

            var report = await _reportRepository.GetReportByIdAsync(reportId);
            if (report == null)
            {
                _logger.ReportNotFound(reportId);
                return Result.Failure("Доклад не найден");
            }

            if (report.UserId != userId && report.AuthorId != userId)
            {
                _logger.UnauthorizedReportAccess(reportId, userId);
                return Result.Failure("Доступ к отчету запрещен");
            }

            if (report.Status >= ReportStatus.ThesisApproved)
            {
                _logger.ApprovedReportModificationAttempt(reportId);
                return Result.Failure("Невозможно удалить утвержденный отчет");
            }

            _fileService.DeleteFile(report.FilePath);
            await _reportRepository.DeleteReportAsync(reportId);

            _logger.ReportDeleted(reportId, userId);

            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.ReportDeletionFailed(reportId, userId, ex);
            return Result.Failure($"Ошибка при удалении отчета: {ex.Message}");
        }
    }

    public async Task<Result<FileStreamResult>> DownloadReportAsync(Guid reportId, Guid userId)
    {
        try
        {
            _logger.ReportDownloadStarted(reportId, userId);

            var report = await _reportRepository.GetReportByIdAsync(reportId);
            if (report == null)
            {
                _logger.ReportNotFound(reportId);
                return Result<FileStreamResult>.Failure("Доклад не найден");
            }

            if (report.UserId != userId && report.AuthorId != userId)
            {
                _logger.UnauthorizedReportAccess(reportId, userId);
                return Result<FileStreamResult>.Failure("Доступ к отчету запрещен");
            }

            var (fileStream, contentType, fileName) = _fileService.GetFile(report.FilePath);

            _logger.ReportDownloaded(reportId, userId);

            return Result<FileStreamResult>.Success(
                new FileStreamResult(fileStream, contentType)
                {
                    FileDownloadName = fileName
                });
        }
        catch (Exception ex)
        {
            _logger.ReportDownloadFailed(reportId, userId, ex);
            return Result<FileStreamResult>.Failure($"Ошибка при загрузке отчета: {ex.Message}");
        }
    }

    private Result ValidateFile(IFormFile file)
    {
        var extension = Path.GetExtension(file.FileName).ToLower();

        if (!AllowedExtensions.Contains(extension))
            return Result.Failure("Допустимы только файлы .doc и .docx");

        return Result.Success();
    }

    private ReportDTO ToReportDTO(Reports report) => new()
    {
        Id = report.Id,
        ReportTheme = report.ReportTheme,
        Section = EnumDescriptionGetter.Handle(report.Section),
        WorkType = EnumDescriptionGetter.Handle(report.WorkType),
        UploadedAt = TimeZoneInfo.ConvertTimeFromUtc(
            report.UploadedAt,
            TimeZoneInfo.FindSystemTimeZoneById("Russian Standard Time")),
        LastUpdatedAt = TimeZoneInfo.ConvertTimeFromUtc(
            report.LastUpdatedAt,
            TimeZoneInfo.FindSystemTimeZoneById("Russian Standard Time")),
    };

    private EditReportDTO ToEditReportDTO(Reports report) => new()
    {
        Id = report.Id,
        ReportTheme = report.ReportTheme,
        Section = report.Section,
        WorkType = report.WorkType,
        CurrentFileName = Path.GetFileName(report.FilePath),
        CurrentFilePath = report.FilePath,
        CurrentFileUploadDate = report.LastUpdatedAt
    };
}
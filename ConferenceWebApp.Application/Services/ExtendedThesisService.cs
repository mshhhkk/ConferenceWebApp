using ConferenceWebApp.Application.DTOs.ReportsDTOs;
using ConferenceWebApp.Application.Interfaces.Repositories;
using ConferenceWebApp.Application.Interfaces.Services;
using ConferenceWebApp.Domain;
using ConferenceWebApp.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace ConferenceWebApp.Application.Services;

public class ExtendedThesisService(
    IReportsRepository reportsRepository,
    IUserProfileRepository userProfileRepository,
    ILogger<ExtendedThesisService> logger) : IExtendedThesisService
{
    private readonly IReportsRepository _reportsRepository = reportsRepository;
    private readonly IUserProfileRepository _userProfileRepository = userProfileRepository;
    private readonly ILogger<ExtendedThesisService> _logger = logger;

    public async Task<Result<ExtendedThesisDTO>> GetExtendedThesisesAsync(Guid userId)
    {
        _logger.ExtendedThesisRequested(userId);

        var profile = await _userProfileRepository.GetByUserIdAsync(userId);
        if (profile == null || profile.Status < ParticipantStatus.ProfileCompleted)
        {
            _logger.ExtendedThesisProfileIncomplete(userId);
            return Result<ExtendedThesisDTO>.Failure("Вы не зарегистрированы на конференцию.");
        }

        var reports = await _reportsRepository.GetApprovedReportsByUserIdAsync(userId);
        if (reports == null)
        {
            _logger.ApprovedReportsNotFound(userId);
            return Result<ExtendedThesisDTO>.Failure("У вас нет одобренных докладов.");
        }

        var dto = new ExtendedThesisDTO
        {
            ReportsWithTheses = reports
                .Where(r => r.ExtThesis != null && r.Status == ReportStatus.ThesisApproved)
                .Select(r => new ReportDTO
                {
                    Id = r.Id,
                    ReportTheme = r.ReportTheme,
                    Section = EnumDescriptionGetter.Handle(r.Section),
                    WorkType = EnumDescriptionGetter.Handle(r.WorkType),
                    UploadedAt = r.UploadedAt,
                    LastUpdatedAt = r.LastUpdatedAt,
                }).ToList(),

            ReportsWithoutTheses = reports
                .Where(r => r.ExtThesis == null && r.Status == ReportStatus.ThesisApproved)
                .Select(r => new ReportDTO
                {
                    Id = r.Id,
                    ReportTheme = r.ReportTheme,
                    Section = EnumDescriptionGetter.Handle(r.Section),
                    WorkType = EnumDescriptionGetter.Handle(r.WorkType),
                    UploadedAt = r.UploadedAt,
                    LastUpdatedAt = r.LastUpdatedAt,
                }).ToList()
        };

        _logger.ExtendedThesisLoaded(
            userId,
            dto.ReportsWithTheses.Count,
            dto.ReportsWithoutTheses.Count);

        return Result<ExtendedThesisDTO>.Success(dto);
    }

    public async Task<Result<EditExtendedThesisDTO>> GetThesisAsync(Guid userId, Guid reportId)
    {
        _logger.ExtendedThesisEditRequested(reportId, userId);

        var profile = await _userProfileRepository.GetByUserIdAsync(userId);
        if (profile == null || profile.Status < ParticipantStatus.ProfileCompleted)
        {
            _logger.ExtendedThesisProfileIncomplete(userId);
            return Result<EditExtendedThesisDTO>.Failure("Вы не зарегистрированы на конференцию.");
        }

        var report = await _reportsRepository.GetReportByIdAsync(reportId);

        if (report == null)
        {
            _logger.ReportNotFound(reportId);
            return Result<EditExtendedThesisDTO>.Failure("Доклад не найден");
        }

        if (report.Status < ReportStatus.ThesisApproved)
        {
            _logger.ExtendedThesisNotApproved(reportId);
            return Result<EditExtendedThesisDTO>.Failure("У вас нет доступных одобренных тезисов");
        }

        var dto = new EditExtendedThesisDTO
        {
            ReportId = report.Id,
            ReportTheme = report.ReportTheme,
            Organization = profile.Organization!,
            ExtThesis = report.ExtThesis
        };

        _logger.ExtendedThesisLoadedForEdit(report.Id);

        return Result<EditExtendedThesisDTO>.Success(dto);
    }

    public async Task<Result> TryUpdateExtendedThesisAsync(Guid userId, EditExtendedThesisDTO dto)
    {
        _logger.ExtendedThesisUpdateStarted(dto.ReportId, userId);

        var report = await _reportsRepository.GetReportByIdAsync(dto.ReportId);
        if (report == null)
        {
            _logger.ReportNotFound(dto.ReportId);
            return Result.Failure("Доклад не найден");
        }

        if (report.Status < ReportStatus.ThesisApproved)
        {
            _logger.ExtendedThesisNotApproved(dto.ReportId);
            return Result.Failure("У вас нет доступных одобренных тезисов");
        }

        if (report.Status == ReportStatus.ExtendedThesisApproved)
        {
            _logger.ExtendedThesisAlreadyApproved(dto.ReportId);
            return Result.Failure("Невозможно изменить одобренный доклад");
        }

        report.ExtThesis = dto.ExtThesis;
        report.Status = ReportStatus.SubmittedExtendedThesis;

        await _reportsRepository.UpdateReportAsync(report);

        _logger.ExtendedThesisUpdated(dto.ReportId, userId);

        return Result.Success();
    }
}
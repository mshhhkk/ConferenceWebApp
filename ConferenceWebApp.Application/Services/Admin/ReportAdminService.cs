using ConferenceWebApp.Application.DTOs.Admin;
using ConferenceWebApp.Application.Interfaces.Repositories;
using ConferenceWebApp.Application.Interfaces.Services.Admin;
using ConferenceWebApp.Domain.Entities;
using ConferenceWebApp.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using ConferenceWebApp.Domain;

namespace ConferenceWebApp.Application.Services.Admin;

public class ReportAdminService(
    IReportsRepository reportsRepository,
    IUserProfileRepository userProfileRepository,
    UserManager<User> userManager,
    ILogger<ReportAdminService> logger) : IReportAdminService
{
    private readonly IReportsRepository _reportsRepository = reportsRepository;
    private readonly IUserProfileRepository _userProfileRepository = userProfileRepository;
    private readonly UserManager<User> _userManager = userManager;
    private readonly ILogger<ReportAdminService> _logger = logger;

    public async Task<AdminFilteredReportsListDTO> GetFilteredReportsAsync(string? search)
    {
        _logger.ReportsFilterRequested(search);

        var pendingReports = await _reportsRepository.GetPendingReportsAsync();
        var approvedReports = await _reportsRepository.GetApprovedReportsAsync();
        var rejectedReports = await _reportsRepository.GetRejectedReportsAsync();
        var pendingExtendedTheses = await _reportsRepository.GetPendingExtendedThesesAsync();
        var approvedExtendedTheses = await _reportsRepository.GetApprovedExtendedThesesAsync();
        var rejectedExtendedTheses = await _reportsRepository.GetRejectedExtendedThesesAsync();

        List<UserProfile>? filteredUsers = null;

        if (!string.IsNullOrWhiteSpace(search))
        {
            filteredUsers = await _userProfileRepository.SearchByFullNameAsync(search);
            _logger.ReportsSearchUsersFound(filteredUsers.Count);
        }

        List<Reports> Filter(List<Reports> reports)
        {
            if (filteredUsers == null)
                return reports;

            var matchedIds = filteredUsers.Select(u => u.UserId).ToHashSet();
            return reports.Where(r => matchedIds.Contains(r.UserId)).ToList();
        }

        async Task<List<AdminReportDTO>> Map(List<Reports> reports)
        {
            var dtos = new List<AdminReportDTO>();

            foreach (var r in reports)
            {
                var dto = new AdminReportDTO
                {
                    ReportId = r.Id,
                    Title = r.ReportTheme,
                    FilePath = r.FilePath,
                    Status = r.Status,
                };

                if (r.UserId != Guid.Empty)
                {
                    var user = await _userManager.FindByIdAsync(r.UserId.ToString());
                    dto.AuthorEmail = user?.Email ?? "";

                    var profile = await _userProfileRepository.GetByUserIdAsync(r.UserId);

                    if (profile != null)
                    {
                        dto.AuthorFullName = $"{profile.LastName} {profile.FirstName} {profile.MiddleName}";
                        dto.Organization = profile.Organization!;
                    }
                }

                dtos.Add(dto);
            }

            _logger.ReportsDtoMapped(dtos.Count);

            return dtos;
        }

        var result = new AdminFilteredReportsListDTO
        {
            SearchQuery = search ?? "",
            PendingReports = await Map(Filter(pendingReports)),
            ApprovedReports = await Map(Filter(approvedReports)),
            RejectedReports = await Map(Filter(rejectedReports)),
            PendingExtendedTheses = await Map(Filter(pendingExtendedTheses)),
            ApprovedExtendedTheses = await Map(Filter(approvedExtendedTheses)),
            RejectedExtendedTheses = await Map(Filter(rejectedExtendedTheses)),
        };

        _logger.ReportsFilterCompleted(
            result.PendingReports.Count,
            result.ApprovedReports.Count,
            result.RejectedReports.Count,
            result.PendingExtendedTheses.Count,
            result.ApprovedExtendedTheses.Count,
            result.RejectedExtendedTheses.Count);

        return result;
    }

    public async Task<string?> GetReportFilePathAsync(Guid id)
    {
        var report = await _reportsRepository.GetReportByIdAsync(id);

        if (report == null)
        {
            _logger.ReportNotFound(id);
            return null;
        }

        return string.IsNullOrEmpty(report.FilePath) ? null : report.FilePath;
    }

    public async Task<Result> TryApproveReportAsync(Guid id)
    {
        _logger.ExtendedThesisApproving(id);

        var report = await _reportsRepository.GetReportByIdAsync(id);
        var userProfile = await _userProfileRepository.GetUserProfileByReportIdAsync(id);

        if (userProfile == null || report == null)
        {
            _logger.ReportApproveFailed(id, report != null, userProfile != null);
            return Result.Failure("Доклад или профиль пользователя не найден.");
        }

        report.Status = ReportStatus.ThesisApproved;

        userProfile.ParticipantType = ParticipantType.Speaker;
        userProfile.ApprovalStatus = UserApprovalStatus.ThesisApproved;

        await _userProfileRepository.UpdateAsync(userProfile);
        await _reportsRepository.UpdateReportAsync(report);

        _logger.ReportApproved(id);

        return Result.Success();
    }

    public async Task<Result> TryRollbackReportAsync(Guid id)
    {
        _logger.ReportRollbackStarted(id);

        var report = await _reportsRepository.GetReportByIdAsync(id);
        var userProfile = await _userProfileRepository.GetUserProfileByReportIdAsync(id);

        if (userProfile == null || report == null)
        {
            _logger.ReportRollbackFailed(id, report != null, userProfile != null);
            return Result.Failure("Доклад или профиль пользователя не найден.");
        }

        report.Status = ReportStatus.SubmittedThesis;

        userProfile.ParticipantType = ParticipantType.Spectator;

        await _reportsRepository.UpdateReportAsync(report);

        _logger.ReportRollbackCompleted(id);

        return Result.Success();
    }

    public async Task<Reports?> GetReportByIdAsync(Guid id)
    {
        var report = await _reportsRepository.GetReportByIdAsync(id);

        _logger.ReportLoaded(id, report != null);

        return report;
    }

    public async Task<Result> TryRejectReportAsync(Guid id, string comment)
    {
        _logger.ReportRejecting(id);

        var report = await _reportsRepository.GetReportByIdAsync(id);

        if (report == null)
        {
            _logger.ReportRejectNotFound(id);
            return Result.Failure("Доклад не найден.");
        }

        report.Status = ReportStatus.ThesisReturnedForCorrection;
        report.RejectionComment = comment;

        await _reportsRepository.UpdateReportAsync(report);

        _logger.ReportRejected(id);
        return Result.Success();
    }

    public async Task<Result> TryApproveExtendedThesisAsync(Guid id)
    {
        _logger.ExtendedThesisApproving(id);

        var report = await _reportsRepository.GetReportByIdAsync(id);

        if (report == null)
        {
            _logger.ExtendedThesisApprovedNotFound(id);
            return Result.Failure("Доклад не найден.");
        }

        var user = await _userProfileRepository.GetUserProfileByReportIdAsync(id);

        if (user == null)
        {
            _logger.UserProfileNotFound(id.ToString());
            return Result.Failure("Профиль пользователя не найден.");
        }

        report.Status = ReportStatus.ExtendedThesisApproved;
        user.ApprovalStatus = UserApprovalStatus.ThesisApproved;

        await _reportsRepository.UpdateReportAsync(report);
        await _userProfileRepository.UpdateAsync(user);

        _logger.ExtendedThesisApproved(id);

        return Result.Success();
    }

    public async Task<Result> TryRejectExtendedThesisAsync(Guid id, string comment)
    {
        _logger.ExtendedThesisRejecting(id);

        var report = await _reportsRepository.GetReportByIdAsync(id);

        if (report == null)
        {
            _logger.ExtendedThesisRejectNotFound(id);
            return Result.Failure("Доклад не найден.");
        }

        report.Status = ReportStatus.ExtendedThesisReturnedForCorrection;
        report.RejectionComment = comment;

        await _reportsRepository.UpdateReportAsync(report);

        _logger.ExtendedThesisRejected(id);

        return Result.Success();
    }
}
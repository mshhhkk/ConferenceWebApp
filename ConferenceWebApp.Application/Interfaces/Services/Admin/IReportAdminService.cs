using ConferenceWebApp.Domain.Entities;

namespace ConferenceWebApp.Application.Interfaces.Services.Admin;

public interface IReportAdminService
{
    Task<AdminFilteredReportsListDTO> GetFilteredReportsAsync(string? search);

    Task<Result> TryApproveReportAsync(Guid id);

    Task<Result> TryRollbackReportAsync(Guid id);

    Task<Reports?> GetReportByIdAsync(Guid id);
    Task<string?> GetReportFilePathAsync(Guid id);
    Task<Result> TryRejectReportAsync(Guid id, string comment);

    Task<Result> TryRejectExtendedThesisAsync(Guid id, string comment);

    Task<Result> TryApproveExtendedThesisAsync(Guid id);


}
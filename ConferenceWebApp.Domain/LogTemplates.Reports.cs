using Microsoft.Extensions.Logging;

namespace ConferenceWebApp.Domain;

public static partial class LogTemplates
{
    [LoggerMessage(EventId = 1000, Level = LogLevel.Information, Message = "Запрошен список докладов UserId={UserId}")]
    public static partial void ReportsRequested(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 1001, Level = LogLevel.Information, Message = "Получен список докладов Count={Count}, UserId={UserId}")]
    public static partial void ReportsLoaded(this ILogger logger, int count, Guid userId);

    [LoggerMessage(EventId = 1002, Level = LogLevel.Error, Message = "Ошибка при получении списка докладов UserId={UserId}")]
    public static partial void ReportsLoadFailed(this ILogger logger, Guid userId, Exception ex);

    [LoggerMessage(EventId = 1100, Level = LogLevel.Information, Message = "Запрошен доклад ReportId={ReportId}, UserId={UserId}")]
    public static partial void ReportRequested(this ILogger logger, Guid reportId, Guid userId);

    [LoggerMessage(EventId = 1101, Level = LogLevel.Warning, Message = "Доклад не найден ReportId={ReportId}")]
    public static partial void ReportNotFound(this ILogger logger, Guid reportId);

    [LoggerMessage(EventId = 1102, Level = LogLevel.Warning, Message = "Попытка доступа к чужому докладу ReportId={ReportId}, UserId={UserId}")]
    public static partial void UnauthorizedReportAccess(this ILogger logger, Guid reportId, Guid userId);

    [LoggerMessage(EventId = 1103, Level = LogLevel.Warning, Message = "Попытка изменения утвержденного доклада ReportId={ReportId}")]
    public static partial void ApprovedReportModificationAttempt(this ILogger logger, Guid reportId);

    [LoggerMessage(EventId = 1200, Level = LogLevel.Information, Message = "Создание доклада UserId={UserId}, Theme={Theme}")]
    public static partial void ReportCreationStarted(this ILogger logger, Guid userId, string? theme);

    [LoggerMessage(EventId = 1201, Level = LogLevel.Information, Message = "Доклад создан ReportId={ReportId}, UserId={UserId}")]
    public static partial void ReportCreated(this ILogger logger, Guid reportId, Guid userId);

    [LoggerMessage(EventId = 1202, Level = LogLevel.Warning, Message = "Попытка создания доклада без заполненного профиля UserId={UserId}")]
    public static partial void IncompleteProfileReportCreation(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 1203, Level = LogLevel.Error, Message = "Ошибка при создании доклада UserId={UserId}")]
    public static partial void ReportCreationFailed(this ILogger logger, Guid userId, Exception ex);

    [LoggerMessage(EventId = 1300, Level = LogLevel.Information, Message = "Обновление доклада ReportId={ReportId}, UserId={UserId}")]
    public static partial void ReportUpdateStarted(this ILogger logger, Guid reportId, Guid userId);

    [LoggerMessage(EventId = 1301, Level = LogLevel.Information, Message = "Доклад обновлён ReportId={ReportId}, UserId={UserId}")]
    public static partial void ReportUpdated(this ILogger logger, Guid reportId, Guid userId);

    [LoggerMessage(EventId = 1302, Level = LogLevel.Error, Message = "Ошибка при обновлении доклада ReportId={ReportId}, UserId={UserId}")]
    public static partial void ReportUpdateFailed(this ILogger logger, Guid reportId, Guid userId, Exception ex);

    [LoggerMessage(EventId = 1400, Level = LogLevel.Information, Message = "Удаление доклада ReportId={ReportId}, UserId={UserId}")]
    public static partial void ReportDeletionStarted(this ILogger logger, Guid reportId, Guid userId);

    [LoggerMessage(EventId = 1401, Level = LogLevel.Information, Message = "Доклад удалён ReportId={ReportId}, UserId={UserId}")]
    public static partial void ReportDeleted(this ILogger logger, Guid reportId, Guid userId);

    [LoggerMessage(EventId = 1402, Level = LogLevel.Error, Message = "Ошибка при удалении доклада ReportId={ReportId}, UserId={UserId}")]
    public static partial void ReportDeletionFailed(this ILogger logger, Guid reportId, Guid userId, Exception ex);

    [LoggerMessage(EventId = 1500, Level = LogLevel.Information, Message = "Скачивание доклада ReportId={ReportId}, UserId={UserId}")]
    public static partial void ReportDownloadStarted(this ILogger logger, Guid reportId, Guid userId);

    [LoggerMessage(EventId = 1501, Level = LogLevel.Information, Message = "Доклад отдан на скачивание ReportId={ReportId}, UserId={UserId}")]
    public static partial void ReportDownloaded(this ILogger logger, Guid reportId, Guid userId);

    [LoggerMessage(EventId = 1502, Level = LogLevel.Error, Message = "Ошибка при скачивании доклада ReportId={ReportId}, UserId={UserId}")]
    public static partial void ReportDownloadFailed(this ILogger logger, Guid reportId, Guid userId, Exception ex);

    [LoggerMessage(EventId = 1600, Level = LogLevel.Warning, Message = "Валидация файла не пройдена Reason={Reason}")]
    public static partial void FileValidationFailed(this ILogger logger, string reason);

    [LoggerMessage(EventId = 1700, Level = LogLevel.Information, Message = "Запрос рефералов докладов UserId={UserId}")]
    public static partial void ReferralReportsRequested(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 1701, Level = LogLevel.Warning, Message = "Нет одобренных докладов для реферала UserId={UserId}")]
    public static partial void ReferralReportsEmpty(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 1702, Level = LogLevel.Information, Message = "Реферальные данные загружены Reports={ReportsCount}, Incoming={IncomingCount}, UserId={UserId}")]
    public static partial void ReferralReportsLoaded(this ILogger logger, int reportsCount, int incomingCount, Guid userId);

    [LoggerMessage(EventId = 1703, Level = LogLevel.Information, Message = "Поиск пользователей для реферала ReportId={ReportId}, Query={Query}")]
    public static partial void ReferralUserSearch(this ILogger logger, Guid reportId, string query);

    [LoggerMessage(EventId = 1704, Level = LogLevel.Information, Message = "Найдено пользователей для реферала Count={Count}, ReportId={ReportId}")]
    public static partial void ReferralUserSearchResult(this ILogger logger, int count, Guid reportId);

    [LoggerMessage(EventId = 1705, Level = LogLevel.Information, Message = "Инициирована передача доклада ReportId={ReportId}, From={FromUserId}, To={ToUserId}")]
    public static partial void ReportReferralStarted(this ILogger logger, Guid reportId, Guid fromUserId, Guid toUserId);

    [LoggerMessage(EventId = 1706, Level = LogLevel.Warning, Message = "Пользователь назначения не найден TargetUserId={TargetUserId}")]
    public static partial void ReportReferralTargetNotFound(this ILogger logger, Guid targetUserId);

    [LoggerMessage(EventId = 1707, Level = LogLevel.Information, Message = "Доклад передан ReportId={ReportId}, TargetUserId={TargetUserId}")]
    public static partial void ReportReferralCompleted(this ILogger logger, Guid reportId, Guid targetUserId);

    [LoggerMessage(EventId = 1708, Level = LogLevel.Information, Message = "Передача доклада подтверждена ReportId={ReportId}, новый ReportId={NewReportId}")]
    public static partial void ReportTransferConfirmed(this ILogger logger, Guid reportId, Guid newReportId);

    [LoggerMessage(EventId = 1709, Level = LogLevel.Information, Message = "Отмена передачи доклада ReportId={ReportId}, UserId={UserId}")]
    public static partial void ReportReferralCancelled(this ILogger logger, Guid reportId, Guid userId);

    [LoggerMessage(EventId = 1710, Level = LogLevel.Warning, Message = "Попытка отмены чужого реферала ReportId={ReportId}, UserId={UserId}")]
    public static partial void ReportReferralUnauthorizedCancel(this ILogger logger, Guid reportId, Guid userId);

    [LoggerMessage(EventId = 3300, Level = LogLevel.Information, Message = "Загрузка расширенных тезисов UserId={UserId}")]
    public static partial void ExtendedThesisRequested(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 3301, Level = LogLevel.Warning, Message = "Пользователь не зарегистрирован или не завершил профиль UserId={UserId}")]
    public static partial void ExtendedThesisProfileIncomplete(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 3302, Level = LogLevel.Warning, Message = "Нет одобренных докладов UserId={UserId}")]
    public static partial void ApprovedReportsNotFound(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 3303, Level = LogLevel.Information, Message = "Загружены расширенные тезисы UserId={UserId}, With={With}, Without={Without}")]
    public static partial void ExtendedThesisLoaded(this ILogger logger, Guid userId, int with, int without);

    [LoggerMessage(EventId = 3304, Level = LogLevel.Information, Message = "Запрос расширенного тезиса ReportId={ReportId}, UserId={UserId}")]
    public static partial void ExtendedThesisEditRequested(this ILogger logger, Guid reportId, Guid userId);

    [LoggerMessage(EventId = 3305, Level = LogLevel.Warning, Message = "Доклад не одобрен для расширенного тезиса ReportId={ReportId}")]
    public static partial void ExtendedThesisNotApproved(this ILogger logger, Guid reportId);

    [LoggerMessage(EventId = 3306, Level = LogLevel.Information, Message = "Расширенный тезис загружен для редактирования ReportId={ReportId}")]
    public static partial void ExtendedThesisLoadedForEdit(this ILogger logger, Guid reportId);

    [LoggerMessage(EventId = 3307, Level = LogLevel.Information, Message = "Обновление расширенного тезиса ReportId={ReportId}, UserId={UserId}")]
    public static partial void ExtendedThesisUpdateStarted(this ILogger logger, Guid reportId, Guid userId);

    [LoggerMessage(EventId = 3308, Level = LogLevel.Warning, Message = "Расширенный тезис уже одобрен ReportId={ReportId}")]
    public static partial void ExtendedThesisAlreadyApproved(this ILogger logger, Guid reportId);

    [LoggerMessage(EventId = 3309, Level = LogLevel.Information, Message = "Расширенный тезис обновлён ReportId={ReportId}, UserId={UserId}")]
    public static partial void ExtendedThesisUpdated(this ILogger logger, Guid reportId, Guid userId);
}
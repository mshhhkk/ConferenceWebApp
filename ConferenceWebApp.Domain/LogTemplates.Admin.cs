using Microsoft.Extensions.Logging;

namespace ConferenceWebApp.Domain;

public partial class LogTemplates
{
    [LoggerMessage(EventId = 7000, Level = LogLevel.Information, Message = "Запрос списка комитетов")]
    public static partial void CommitteesRequested(this ILogger logger);

    [LoggerMessage(EventId = 7001, Level = LogLevel.Information, Message = "Получено комитетов Count={Count}")]
    public static partial void CommitteesLoaded(this ILogger logger, int count);

    [LoggerMessage(EventId = 7002, Level = LogLevel.Error, Message = "Ошибка при получении списка комитетов")]
    public static partial void CommitteesLoadFailed(this ILogger logger, Exception ex);

    [LoggerMessage(EventId = 7003, Level = LogLevel.Information, Message = "Запрос комитета Id={Id}")]
    public static partial void CommitteeRequested(this ILogger logger, Guid id);

    [LoggerMessage(EventId = 7004, Level = LogLevel.Warning, Message = "Комитет не найден Id={Id}")]
    public static partial void CommitteeNotFound(this ILogger logger, Guid id);

    [LoggerMessage(EventId = 7005, Level = LogLevel.Error, Message = "Ошибка при получении комитета Id={Id}")]
    public static partial void CommitteeLoadFailed(this ILogger logger, Exception ex, Guid id);

    [LoggerMessage(EventId = 7006, Level = LogLevel.Information, Message = "Добавление комитета FullName={FullName}")]
    public static partial void CommitteeCreating(this ILogger logger, string? fullName);

    [LoggerMessage(EventId = 7007, Level = LogLevel.Information, Message = "Комитет создан Id={Id}")]
    public static partial void CommitteeCreated(this ILogger logger, Guid id);

    [LoggerMessage(EventId = 7008, Level = LogLevel.Error, Message = "Ошибка при создании комитета FullName={FullName}")]
    public static partial void CommitteeCreateFailed(this ILogger logger, Exception ex, string? fullName);

    [LoggerMessage(EventId = 7009, Level = LogLevel.Information, Message = "Редактирование комитета Id={Id}")]
    public static partial void CommitteeUpdating(this ILogger logger, Guid id);

    [LoggerMessage(EventId = 7010, Level = LogLevel.Warning, Message = "Комитет для редактирования не найден Id={Id}")]
    public static partial void CommitteeUpdateNotFound(this ILogger logger, Guid id);

    [LoggerMessage(EventId = 7011, Level = LogLevel.Information, Message = "Комитет обновлён Id={Id}")]
    public static partial void CommitteeUpdated(this ILogger logger, Guid id);

    [LoggerMessage(EventId = 7012, Level = LogLevel.Error, Message = "Ошибка при обновлении комитета Id={Id}")]
    public static partial void CommitteeUpdateFailed(this ILogger logger, Exception ex, Guid id);

    [LoggerMessage(EventId = 7013, Level = LogLevel.Information, Message = "Удаление комитета Id={Id}")]
    public static partial void CommitteeDeleting(this ILogger logger, Guid id);

    [LoggerMessage(EventId = 7014, Level = LogLevel.Information, Message = "Комитет удалён Id={Id}")]
    public static partial void CommitteeDeleted(this ILogger logger, Guid id);

    [LoggerMessage(EventId = 7015, Level = LogLevel.Error, Message = "Ошибка при удалении комитета Id={Id}")]
    public static partial void CommitteeDeleteFailed(this ILogger logger, Exception ex, Guid id);

    [LoggerMessage(EventId = 7016, Level = LogLevel.Information, Message = "Сохранение фото комитета FileName={FileName}, Length={Length}")]
    public static partial void CommitteePhotoSaving(this ILogger logger, string fileName, long length);

    [LoggerMessage(EventId = 7017, Level = LogLevel.Warning, Message = "Пустое фото комитета")]
    public static partial void CommitteePhotoEmpty(this ILogger logger);

    [LoggerMessage(EventId = 7018, Level = LogLevel.Information, Message = "Фото комитета сохранено Path={Path}, Url={Url}")]
    public static partial void CommitteePhotoSaved(this ILogger logger, string path, string url);

    [LoggerMessage(EventId = 7019, Level = LogLevel.Error, Message = "Ошибка при сохранении фото комитета")]
    public static partial void CommitteePhotoSaveFailed(this ILogger logger, Exception ex);

    [LoggerMessage(EventId = 7100, Level = LogLevel.Information, Message = "Запрос пользователей с квитанциями")]
    public static partial void ReceiptUsersRequested(this ILogger logger);

    [LoggerMessage(EventId = 7101, Level = LogLevel.Information, Message = "Найдено пользователей с квитанциями Count={Count}")]
    public static partial void ReceiptUsersLoaded(this ILogger logger, int count);

    [LoggerMessage(EventId = 7102, Level = LogLevel.Error, Message = "Ошибка при получении пользователей с квитанциями")]
    public static partial void ReceiptUsersLoadFailed(this ILogger logger, Exception ex);

    [LoggerMessage(EventId = 7103, Level = LogLevel.Information, Message = "Подтверждение оплаты UserId={UserId}")]
    public static partial void PaymentConfirming(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 7104, Level = LogLevel.Warning, Message = "Профиль пользователя не найден UserId={UserId}")]
    public static partial void PaymentUserNotFound(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 7105, Level = LogLevel.Information, Message = "Оплата подтверждена UserId={UserId}")]
    public static partial void PaymentConfirmed(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 7106, Level = LogLevel.Error, Message = "Ошибка подтверждения оплаты UserId={UserId}")]
    public static partial void PaymentConfirmFailed(this ILogger logger, Exception ex, Guid userId);

    [LoggerMessage(EventId = 7200, Level = LogLevel.Information, Message = "Админ-фильтр докладов Search={Search}")]
    public static partial void ReportsFilterRequested(this ILogger logger, string? search);

    [LoggerMessage(EventId = 7201, Level = LogLevel.Information, Message = "Найдено пользователей по поиску Count={Count}")]
    public static partial void ReportsSearchUsersFound(this ILogger logger, int count);

    [LoggerMessage(EventId = 7202, Level = LogLevel.Information, Message = "Сформировано DTO Count={Count}")]
    public static partial void ReportsDtoMapped(this ILogger logger, int count);

    [LoggerMessage(EventId = 7203, Level = LogLevel.Information, Message = "Фильтр докладов сформирован Pending={Pending}, Approved={Approved}, Rejected={Rejected}, PendingExtended={PendingExtended}, ApprovedExtended={ApprovedExtended}, RejectedExtended={RejectedExtended}")]
    public static partial void ReportsFilterCompleted(this ILogger logger, int pending, int approved, int rejected, int pendingExtended, int approvedExtended, int rejectedExtended);

    [LoggerMessage(EventId = 7204, Level = LogLevel.Information, Message = "Файл доклада найден ReportId={ReportId}, Path={Path}")]
    public static partial void ReportFileFound(this ILogger logger, Guid reportId, string? path);

    [LoggerMessage(EventId = 7205, Level = LogLevel.Information, Message = "Одобрение тезиса ReportId={ReportId}")]
    public static partial void ReportApproving(this ILogger logger, Guid reportId);

    [LoggerMessage(EventId = 7206, Level = LogLevel.Warning, Message = "Невозможно одобрить тезис ReportId={ReportId}, HasReport={HasReport}, HasProfile={HasProfile}")]
    public static partial void ReportApproveFailed(this ILogger logger, Guid reportId, bool hasReport, bool hasProfile);

    [LoggerMessage(EventId = 7207, Level = LogLevel.Information, Message = "Тезис одобрен ReportId={ReportId}")]
    public static partial void ReportApproved(this ILogger logger, Guid reportId);

    [LoggerMessage(EventId = 7208, Level = LogLevel.Information, Message = "Откат тезиса ReportId={ReportId}")]
    public static partial void ReportRollbackStarted(this ILogger logger, Guid reportId);

    [LoggerMessage(EventId = 7209, Level = LogLevel.Warning, Message = "Невозможно откатить тезис ReportId={ReportId}, HasReport={HasReport}, HasProfile={HasProfile}")]
    public static partial void ReportRollbackFailed(this ILogger logger, Guid reportId, bool hasReport, bool hasProfile);

    [LoggerMessage(EventId = 7210, Level = LogLevel.Information, Message = "Откат тезиса выполнен ReportId={ReportId}")]
    public static partial void ReportRollbackCompleted(this ILogger logger, Guid reportId);

    [LoggerMessage(EventId = 7211, Level = LogLevel.Information, Message = "Получение доклада ReportId={ReportId}, Found={Found}")]
    public static partial void ReportLoaded(this ILogger logger, Guid reportId, bool found);

    [LoggerMessage(EventId = 7212, Level = LogLevel.Information, Message = "Возврат тезиса на доработку ReportId={ReportId}")]
    public static partial void ReportRejecting(this ILogger logger, Guid reportId);

    [LoggerMessage(EventId = 7213, Level = LogLevel.Warning, Message = "Невозможно вернуть тезис на доработку ReportId={ReportId}")]
    public static partial void ReportRejectNotFound(this ILogger logger, Guid reportId);

    [LoggerMessage(EventId = 7214, Level = LogLevel.Information, Message = "Тезис возвращён на доработку ReportId={ReportId}")]
    public static partial void ReportRejected(this ILogger logger, Guid reportId);

    [LoggerMessage(EventId = 7215, Level = LogLevel.Information, Message = "Одобрение расширенных тезисов ReportId={ReportId}")]
    public static partial void ExtendedThesisApproving(this ILogger logger, Guid reportId);

    [LoggerMessage(EventId = 7216, Level = LogLevel.Information, Message = "Расширенные тезисы одобрены ReportId={ReportId}")]
    public static partial void ExtendedThesisApproved(this ILogger logger, Guid reportId);

    [LoggerMessage(EventId = 7218, Level = LogLevel.Warning, Message = "Нельзя одобрить расширенные тезисы, доклад не найден ReportId={ReportId}")]
    public static partial void ExtendedThesisApprovedNotFound(this ILogger logger, Guid reportId);

    [LoggerMessage(EventId = 7217, Level = LogLevel.Information, Message = "Отклонение расширенных тезисов ReportId={ReportId}")]
    public static partial void ExtendedThesisRejecting(this ILogger logger, Guid reportId);

    [LoggerMessage(EventId = 7218, Level = LogLevel.Warning, Message = "Нельзя отклонить расширенные тезисы, доклад не найден ReportId={ReportId}")]
    public static partial void ExtendedThesisRejectNotFound(this ILogger logger, Guid reportId);

    [LoggerMessage(EventId = 7219, Level = LogLevel.Information, Message = "Расширенные тезисы отклонены ReportId={ReportId}")]
    public static partial void ExtendedThesisRejected(this ILogger logger, Guid reportId);

    [LoggerMessage(EventId = 7300, Level = LogLevel.Information, Message = "Запрос сгруппированного расписания")]
    public static partial void ScheduleGroupedRequested(this ILogger logger);

    [LoggerMessage(EventId = 7301, Level = LogLevel.Information, Message = "Добавление события расписания Date={Date}, Description={Description}")]
    public static partial void ScheduleCreating(this ILogger logger, DateOnly date, string description);

    [LoggerMessage(EventId = 7302, Level = LogLevel.Information, Message = "Событие расписания создано")]
    public static partial void ScheduleCreated(this ILogger logger);

    [LoggerMessage(EventId = 7303, Level = LogLevel.Information, Message = "Запрос расписания для редактирования Id={Id}")]
    public static partial void ScheduleEditRequested(this ILogger logger, Guid id);

    [LoggerMessage(EventId = 7304, Level = LogLevel.Warning, Message = "Расписание не найдено Id={Id}")]
    public static partial void ScheduleNotFound(this ILogger logger, Guid id);

    [LoggerMessage(EventId = 7305, Level = LogLevel.Information, Message = "Обновление расписания Id={Id}")]
    public static partial void ScheduleUpdating(this ILogger logger, Guid id);

    [LoggerMessage(EventId = 7306, Level = LogLevel.Information, Message = "Расписание обновлено Id={Id}")]
    public static partial void ScheduleUpdated(this ILogger logger, Guid id);

    [LoggerMessage(EventId = 7307, Level = LogLevel.Information, Message = "Удаление расписания Id={Id}")]
    public static partial void ScheduleDeleting(this ILogger logger, Guid id);

    [LoggerMessage(EventId = 7308, Level = LogLevel.Information, Message = "Расписание удалено Id={Id}")]
    public static partial void ScheduleDeleted(this ILogger logger, Guid id);
}

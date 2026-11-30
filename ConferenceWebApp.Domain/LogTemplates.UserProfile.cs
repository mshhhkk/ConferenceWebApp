using Microsoft.Extensions.Logging;

namespace ConferenceWebApp.Domain;

public partial class LogTemplates
{
    [LoggerMessage(EventId = 2000, Level = LogLevel.Information, Message = "Запрос профиля UserId={UserId}")]
    public static partial void UserProfileRequested(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 2001, Level = LogLevel.Warning, Message = "Профиль пользователя не найден UserId={UserId}")]
    public static partial void UserProfileNotFound(this ILogger logger, string userId);

    [LoggerMessage(EventId = 2002, Level = LogLevel.Information, Message = "Админ-запрос профиля UserId={UserId}")]
    public static partial void AdminUserProfileRequested(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 2003, Level = LogLevel.Warning, Message = "Админ-профиль не найден UserId={UserId}")]
    public static partial void AdminUserProfileNotFound(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 2004, Level = LogLevel.Information, Message = "Сокращённое имя получено Email={Email}, Username={Username}")]
    public static partial void UserNameByEmailResolved(this ILogger logger, string email, string username);

    [LoggerMessage(EventId = 2005, Level = LogLevel.Warning, Message = "Профиль по email не найден Email={Email}")]
    public static partial void UserProfileByEmailNotFound(this ILogger logger, string email);

    [LoggerMessage(EventId = 2006, Level = LogLevel.Information, Message = "Запрошены все профили пользователей")]
    public static partial void AllUserProfilesRequested(this ILogger logger);

    [LoggerMessage(EventId = 2007, Level = LogLevel.Warning, Message = "Список профилей пуст")]
    public static partial void UserProfilesEmpty(this ILogger logger);

    [LoggerMessage(EventId = 2008, Level = LogLevel.Information, Message = "Возвращено профилей Count={Count}")]
    public static partial void UserProfilesLoaded(this ILogger logger, int count);

    [LoggerMessage(EventId = 2009, Level = LogLevel.Information, Message = "Запрос профиля для редактирования UserId={UserId}")]
    public static partial void ProfileEditRequested(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 2010, Level = LogLevel.Information, Message = "Профиль сформирован для редактирования UserId={UserId}")]
    public static partial void ProfileEditLoaded(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 2011, Level = LogLevel.Error, Message = "Ошибка при получении профиля для редактирования UserId={UserId}")]
    public static partial void ProfileEditFailed(this ILogger logger, Guid userId, Exception ex);

    [LoggerMessage(EventId = 2100, Level = LogLevel.Information, Message = "Обновление профиля UserId={UserId}")]
    public static partial void ProfileUpdateStarted(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 2101, Level = LogLevel.Information, Message = "Профиль обновлён UserId={UserId}")]
    public static partial void ProfileUpdated(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 2102, Level = LogLevel.Warning, Message = "Попытка удалить дефолтное фото UserId={UserId}")]
    public static partial void DefaultPhotoRemoveAttempt(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 2103, Level = LogLevel.Information, Message = "Удаление пользовательского фото UserId={UserId}")]
    public static partial void PhotoRemovalStarted(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 2104, Level = LogLevel.Information, Message = "Новое фото загружено UserId={UserId}, Path={Path}")]
    public static partial void PhotoUpdated(this ILogger logger, Guid userId, string path);

    [LoggerMessage(EventId = 2105, Level = LogLevel.Error, Message = "Ошибка при обновлении профиля UserId={UserId}")]
    public static partial void ProfileUpdateFailed(this ILogger logger, Guid userId, Exception ex);

    [LoggerMessage(EventId = 2200, Level = LogLevel.Information, Message = "Генерация приглашения UserId={UserId}")]
    public static partial void InvitationGenerationStarted(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 2201, Level = LogLevel.Information, Message = "Приглашение сформировано UserId={UserId}, Reports={Count}")]
    public static partial void InvitationGenerated(this ILogger logger, Guid userId, int count);

    [LoggerMessage(EventId = 2202, Level = LogLevel.Error, Message = "Ошибка при генерации приглашения UserId={UserId}")]
    public static partial void InvitationFailed(this ILogger logger, Guid userId, Exception ex);

    [LoggerMessage(EventId = 2300, Level = LogLevel.Information, Message = "Админ-обновление профиля UserId={UserId}")]
    public static partial void AdminProfileUpdateStarted(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 2301, Level = LogLevel.Warning, Message = "Пользователь не найден при админ-обновлении UserId={UserId}")]
    public static partial void AdminUserNotFound(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 2302, Level = LogLevel.Information, Message = "Админ-обновление профиля завершено UserId={UserId}")]
    public static partial void AdminProfileUpdated(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 2303, Level = LogLevel.Error, Message = "Ошибка при админ-обновлении профиля UserId={UserId}")]
    public static partial void AdminProfileUpdateFailed(this ILogger logger, Guid userId, Exception ex);

    [LoggerMessage(EventId = 2400, Level = LogLevel.Information, Message = "Старт удаления аккаунта UserId={UserId}")]
    public static partial void AccountDeletionStarted(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 2401, Level = LogLevel.Information, Message = "Удалено докладов Count={Count} UserId={UserId}")]
    public static partial void AccountReportsDeleted(this ILogger logger, int count, Guid userId);

    [LoggerMessage(EventId = 2402, Level = LogLevel.Warning, Message = "Не удалось удалить файл доклада Path={Path}, ReportId={ReportId}")]
    public static partial void ReportFileDeleteFailed(this ILogger logger, string path, Guid reportId, Exception ex);
}
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConferenceWebApp.Domain;

public partial class LogTemplates
{
    [LoggerMessage(EventId = 3500, Level = LogLevel.Information, Message = "Получение чека UserId={UserId}")]
    public static partial void ReceiptRequested(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 3501, Level = LogLevel.Warning, Message = "Профиль не найден или не завершён UserId={UserId}")]
    public static partial void ReceiptProfileInvalid(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 3502, Level = LogLevel.Information, Message = "Чек успешно получен UserId={UserId}")]
    public static partial void ReceiptLoaded(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 3503, Level = LogLevel.Error, Message = "Ошибка при получении чека UserId={UserId}")]
    public static partial void ReceiptLoadFailed(this ILogger logger, Guid userId, Exception ex);

    [LoggerMessage(EventId = 3504, Level = LogLevel.Information, Message = "Загрузка чека UserId={UserId}")]
    public static partial void ReceiptUploadStarted(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 3505, Level = LogLevel.Warning, Message = "Попытка загрузки чека после подтверждения участия UserId={UserId}")]
    public static partial void ReceiptUploadRejected(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 3506, Level = LogLevel.Information, Message = "Удалён старый чек UserId={UserId}")]
    public static partial void OldReceiptDeleted(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 3507, Level = LogLevel.Information, Message = "Чек успешно загружен UserId={UserId}")]
    public static partial void ReceiptUploaded(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 3508, Level = LogLevel.Error, Message = "Ошибка при загрузке чека UserId={UserId}")]
    public static partial void ReceiptUploadFailed(this ILogger logger, Guid userId, Exception ex);

    [LoggerMessage(EventId = 3509, Level = LogLevel.Information, Message = "Скачивание чека UserId={UserId}")]
    public static partial void ReceiptDownloadStarted(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 3510, Level = LogLevel.Warning, Message = "Чек не найден UserId={UserId}")]
    public static partial void ReceiptNotFound(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 3511, Level = LogLevel.Information, Message = "Чек успешно скачан UserId={UserId}")]
    public static partial void ReceiptDownloaded(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 3512, Level = LogLevel.Error, Message = "Ошибка при скачивании чека UserId={UserId}")]
    public static partial void ReceiptDownloadFailed(this ILogger logger, Guid userId, Exception ex);
}
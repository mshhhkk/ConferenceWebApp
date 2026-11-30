using Microsoft.Extensions.Logging;

namespace ConferenceWebApp.Domain;

public static partial class LogTemplates
{
    [LoggerMessage(EventId = 3000, Level = LogLevel.Information, Message = "Запрос смены пароля UserId={UserId}")]
    public static partial void PasswordChangeRequested(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 3001, Level = LogLevel.Warning, Message = "Пользователь не найден при смене пароля UserId={UserId}")]
    public static partial void PasswordChangeUserNotFound(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 3002, Level = LogLevel.Warning, Message = "Ошибка смены пароля UserId={UserId}, Errors={Errors}")]
    public static partial void PasswordChangeFailed(this ILogger logger, Guid userId, string errors);

    [LoggerMessage(EventId = 3003, Level = LogLevel.Information, Message = "Пароль успешно изменён UserId={UserId}")]
    public static partial void PasswordChanged(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 3004, Level = LogLevel.Information, Message = "Запрос удаления аккаунта UserId={UserId}")]
    public static partial void AccountDeletionRequested(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 3005, Level = LogLevel.Warning, Message = "Пользователь не найден при удалении аккаунта UserId={UserId}")]
    public static partial void AccountDeletionUserNotFound(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 3006, Level = LogLevel.Information, Message = "Профиль удалён UserId={UserId}")]
    public static partial void AccountProfileDeleted(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 3007, Level = LogLevel.Warning, Message = "Профиль отсутствует при удалении аккаунта UserId={UserId}")]
    public static partial void AccountProfileMissing(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 3008, Level = LogLevel.Information, Message = "Аккаунт успешно удалён UserId={UserId}")]
    public static partial void AccountDeleted(this ILogger logger, Guid userId);

    [LoggerMessage(EventId = 3009, Level = LogLevel.Error, Message = "Ошибка удаления аккаунта UserId={UserId}")]
    public static partial void AccountDeletionFailed(this ILogger logger, Guid userId, Exception ex);

    [LoggerMessage(EventId = 3010, Level = LogLevel.Information, Message = "Запрос восстановления пароля Email={Email}")]
    public static partial void PasswordRecoveryRequested(this ILogger logger, string email);

    [LoggerMessage(EventId = 3011, Level = LogLevel.Information, Message = "Письмо восстановления отправлено Email={Email}")]
    public static partial void PasswordRecoverySent(this ILogger logger, string email);

    [LoggerMessage(EventId = 3012, Level = LogLevel.Error, Message = "Ошибка восстановления пароля Email={Email}")]
    public static partial void PasswordRecoveryFailed(this ILogger logger, string email, Exception ex);

    [LoggerMessage(EventId = 3013, Level = LogLevel.Information, Message = "Сброс пароля выполнен UserId={UserId}")]
    public static partial void PasswordResetSuccess(this ILogger logger, string userId);

    [LoggerMessage(EventId = 3100, Level = LogLevel.Information, Message = "Регистрация пользователя Email={Email}")]
    public static partial void RegistrationStarted(this ILogger logger, string email);

    [LoggerMessage(EventId = 3101, Level = LogLevel.Warning, Message = "Регистрация отклонена (уже существует) Email={Email}")]
    public static partial void RegistrationDuplicate(this ILogger logger, string email);

    [LoggerMessage(EventId = 3102, Level = LogLevel.Error, Message = "Ошибка регистрации Email={Email}, Errors={Errors}")]
    public static partial void RegistrationFailed(this ILogger logger, string email, string errors);

    [LoggerMessage(EventId = 3103, Level = LogLevel.Information, Message = "Пользователь зарегистрирован Email={Email}")]
    public static partial void RegistrationSuccess(this ILogger logger, string email);

    [LoggerMessage(EventId = 3104, Level = LogLevel.Error, Message = "Ошибка подтверждения email Email={Email} для пользователя {userId}")]
    public static partial void EmailConfirmFailed(this ILogger logger, string email, string userId);

    [LoggerMessage(EventId = 3105, Level = LogLevel.Information, Message = "Email подтверждён Email={Email}")]
    public static partial void EmailConfirmed(this ILogger logger, string email);

    [LoggerMessage(EventId = 3106, Level = LogLevel.Warning, Message = "Неуспешный вход Email={Email}")]
    public static partial void LoginFailed(this ILogger logger, string email);

    [LoggerMessage(EventId = 3107, Level = LogLevel.Information, Message = "2FA код отправлен Email={Email}")]
    public static partial void TwoFaSent(this ILogger logger, string email);

    [LoggerMessage(EventId = 3108, Level = LogLevel.Warning, Message = "Неверный 2FA код Email={Email}")]
    public static partial void TwoFaInvalid(this ILogger logger, string email);

    [LoggerMessage(EventId = 3109, Level = LogLevel.Information, Message = "2FA успешно пройден Email={Email}")]
    public static partial void TwoFaSuccess(this ILogger logger, string email);

    [LoggerMessage(EventId = 3110, Level = LogLevel.Information, Message = "Logout Email={Email}")]
    public static partial void Logout(this ILogger logger, string email);

    [LoggerMessage(EventId = 3111, Level = LogLevel.Information, Message = "Повторная отправка подтверждения email Email={Email}")]
    public static partial void ResendConfirmationStarted(this ILogger logger, string email);

    [LoggerMessage(EventId = 3112, Level = LogLevel.Warning, Message = "Повторная отправка отклонена (пользователь не найден) Email={Email}")]
    public static partial void ResendConfirmationUserNotFound(this ILogger logger, string email);

    [LoggerMessage(EventId = 3113, Level = LogLevel.Information, Message = "Email уже подтверждён, повторная отправка не требуется Email={Email}")]
    public static partial void ResendConfirmationAlreadyConfirmed(this ILogger logger, string email);

    [LoggerMessage(EventId = 3114, Level = LogLevel.Information, Message = "Повторное письмо подтверждения отправлено Email={Email}")]
    public static partial void ResendConfirmationSent(this ILogger logger, string email);

    [LoggerMessage(EventId = 3400, Level = LogLevel.Information, Message = "Сгенерирован код двухфакторной аутентификации")]
    public static partial void TwoFactorCodeGenerated(this ILogger logger);

    [LoggerMessage(EventId = 3401, Level = LogLevel.Warning, Message = "Пользователь не найден для сохранения 2FA-кода Email={Email}")]
    public static partial void TwoFactorUserNotFound(this ILogger logger, string email);

    [LoggerMessage(EventId = 3402, Level = LogLevel.Information, Message = "2FA-код сохранён Email={Email}, Expiration={Expiration}")]
    public static partial void TwoFactorCodeStored(this ILogger logger, string email, DateTime expiration);

    [LoggerMessage(EventId = 3403, Level = LogLevel.Warning, Message = "2FA-код не найден Email={Email}")]
    public static partial void TwoFactorCodeNotFound(this ILogger logger, string email);

    [LoggerMessage(EventId = 3404, Level = LogLevel.Warning, Message = "2FA-код истёк Email={Email}, Expiration={Expiration}")]
    public static partial void TwoFactorCodeExpired(this ILogger logger, string email, DateTime expiration);

    [LoggerMessage(EventId = 3405, Level = LogLevel.Warning, Message = "Неверный 2FA-код Email={Email}")]
    public static partial void TwoFactorCodeInvalid(this ILogger logger, string email);

    [LoggerMessage(EventId = 3406, Level = LogLevel.Information, Message = "2FA-код подтверждён Email={Email}")]
    public static partial void TwoFactorCodeValidated(this ILogger logger, string email);
}

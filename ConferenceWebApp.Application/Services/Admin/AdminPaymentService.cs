using ConferenceWebApp.Application.DTOs.Admin;
using ConferenceWebApp.Application.Interfaces.Repositories;
using ConferenceWebApp.Application.Interfaces.Services.Admin;
using ConferenceWebApp.Domain;
using ConferenceWebApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ConferenceWebApp.Application.Services.Admin;

public class AdminPaymentService(
    IUserProfileRepository userProfileRepository,
    ILogger<AdminPaymentService> logger) : IAdminPaymentService
{
    private readonly IUserProfileRepository _userProfileRepository = userProfileRepository;
    private readonly ILogger<AdminPaymentService> _logger = logger;

    public async Task<Result<List<UserWithReceiptDTO>>> GetUsersWithReceiptsAsync()
    {
        _logger.ReceiptUsersRequested();

        try
        {
            var query = _userProfileRepository.GetAllQueryable();

            var users = await query
                .Include(up => up.User)
                .Where(up => !string.IsNullOrEmpty(up.ReceiptFilePath))
                .Select(up => new UserWithReceiptDTO
                {
                    UserId = up.UserId,
                    FullName = $"{up.LastName} {up.FirstName} {up.MiddleName}",
                    Email = up.User.Email!,
                    ReceiptFilePath = up.ReceiptFilePath!,
                    CheckSubbmited = up.Status == ParticipantStatus.CheckSubmitted,
                    CheckAccepted = up.Status == ParticipantStatus.ParticipationConfirmed
                })
                .ToListAsync();

            _logger.ReceiptUsersLoaded(users.Count);

            return Result<List<UserWithReceiptDTO>>.Success(users);
        }
        catch (Exception ex)
        {
            _logger.ReceiptUsersLoadFailed(ex);

            return Result<List<UserWithReceiptDTO>>
                .Failure("Ошибка при получении списка пользователей с квитанциями: " + ex.Message);
        }
    }

    public async Task<Result> MarkPaymentAsPaidAsync(Guid userId)
    {
        _logger.PaymentConfirming(userId);

        try
        {
            var profile = await _userProfileRepository.GetByUserIdAsync(userId);

            if (profile == null)
            {
                _logger.PaymentUserNotFound(userId);
                return Result.Failure("Пользователь не найден.");
            }

            profile.Status = ParticipantStatus.ParticipationConfirmed;

            await _userProfileRepository.UpdateAsync(profile);

            _logger.PaymentConfirmed(userId);

            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.PaymentConfirmFailed(ex, userId);

            return Result.Failure("Ошибка при подтверждении оплаты.");
        }
    }
}

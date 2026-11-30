using ConferenceWebApp.Application;
using ConferenceWebApp.Application.DTOs.PersonalAccountDTOs;
using ConferenceWebApp.Application.Interfaces.Repositories;
using ConferenceWebApp.Application.Interfaces.Services;
using ConferenceWebApp.Domain;
using ConferenceWebApp.Domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace ConferenceWebApp.Application.Services;

public class PaymentService(
    IUserProfileRepository userProfileRepository,
    IFileService fileService,
    ILogger<PaymentService> logger) : IPaymentService
{
    private readonly IUserProfileRepository _userProfileRepository = userProfileRepository;
    private readonly IFileService _fileService = fileService;
    private readonly ILogger<PaymentService> _logger = logger;

    public async Task<Result<ReceiptFileDTO>> GetReceiptByUserIdAsync(Guid userId)
    {
        try
        {
            _logger.ReceiptRequested(userId);

            var profile = await _userProfileRepository.GetByUserIdAsync(userId);

            if (profile == null || profile.Status < ParticipantStatus.ProfileCompleted)
            {
                _logger.ReceiptProfileInvalid(userId);
                return Result<ReceiptFileDTO>.Failure("Вы не зарегистрированы на конференцию.");
            }

            ReceiptFileDTO? receiptFileDto = null;

            if (!string.IsNullOrEmpty(profile.ReceiptFilePath))
            {
                var fileMetadata = _fileService.TryGetFileMetadata(profile.ReceiptFilePath);

                if (fileMetadata.HasValue)
                {
                    receiptFileDto = new ReceiptFileDTO
                    {
                        FileName = fileMetadata.Value.FileName,
                        UploadDate = fileMetadata.Value.UploadDate
                    };
                }
            }

            _logger.ReceiptLoaded(userId);

            return Result<ReceiptFileDTO>.Success(receiptFileDto!);
        }
        catch (Exception ex)
        {
            _logger.ReceiptLoadFailed(userId, ex);
            return Result<ReceiptFileDTO>.Failure("Ошибка при загрузке данных чека.");
        }
    }

    public async Task<Result> UploadReceiptAsync(Guid userId, IFormFile receipt)
    {
        try
        {
            _logger.ReceiptUploadStarted(userId);

            var profile = await _userProfileRepository.GetByUserIdAsync(userId);

            if (profile == null || profile.Status == ParticipantStatus.ParticipationConfirmed)
            {
                _logger.ReceiptUploadRejected(userId);
                return Result.Failure("Оплата уже подтверждена. Загрузка нового чека невозможна.");
            }

            var allowedContentTypes = new[] { "image/jpeg", "image/png", "application/pdf" };
            const long maxSize = 10 * 1024 * 1024;

            if (!string.IsNullOrEmpty(profile.ReceiptFilePath))
            {
                _fileService.DeleteFile(profile.ReceiptFilePath);
                _logger.OldReceiptDeleted(userId);
            }

            var filePath = await _fileService.UpdateFileAsync(
                receipt,
                profile.ReceiptFilePath!,
                "receipts",
                allowedContentTypes,
                maxSize
            );

            profile.ReceiptFilePath = filePath;
            profile.Status = ParticipantStatus.CheckSubmitted;

            await _userProfileRepository.UpdateAsync(profile);

            _logger.ReceiptUploaded(userId);

            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.ReceiptUploadFailed(userId, ex);
            return Result.Failure("Ошибка при загрузке чека.");
        }
    }

    public async Task<Result<(Stream FileStream, string ContentType, string FileName)>> DownloadReceiptAsync(Guid userId)
    {
        try
        {
            _logger.ReceiptDownloadStarted(userId);

            var profile = await _userProfileRepository.GetByUserIdAsync(userId);

            if (profile == null || string.IsNullOrEmpty(profile.ReceiptFilePath))
            {
                _logger.ReceiptNotFound(userId);
                return Result<(Stream, string, string)>.Failure("Чек не найден.");
            }

            var fileResult = _fileService.GetFile(profile.ReceiptFilePath);

            _logger.ReceiptDownloaded(userId);

            return Result<(Stream, string, string)>.Success(fileResult);
        }
        catch (Exception ex)
        {
            _logger.ReceiptDownloadFailed(userId, ex);
            return Result<(Stream, string, string)>.Failure("Ошибка при скачивании чека.");
        }
    }
}